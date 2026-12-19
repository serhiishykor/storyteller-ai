using System.Runtime.CompilerServices;
using System.Text;
using Anthropic;
using Anthropic.Models.Messages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StoryTeller.Database.Infrastructure;
using StoryTeller.Models.Config;
using StoryTeller.Models.Enums.Chat;

namespace StoryTeller.Services.LLMChat
{
    internal class LLMChatService(AnthropicClient client, IOptions<LLMConfig> options, IUnitOfWork unitOfWork) : ILLMChatService
    {
        public async IAsyncEnumerable<string> StreamAsync(Guid conversationId, string prompt, string? systemPrompt = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var conversationsRepo = unitOfWork.Repository<Models.Entities.Chat.Conversation>();
            var messagesRepo = unitOfWork.Repository<Models.Entities.Chat.Message>();

            var conversation = await conversationsRepo.AsQueryable().FirstOrDefaultAsync(c => c.Id == conversationId, cancellationToken);

            if (conversation == null)
            {
                conversation = new()
                {
                    Id = conversationId,
                    CreatedAtUtc = DateTime.UtcNow
                };

                await conversationsRepo.AddAsync(conversation, cancellationToken);
            }

            var messages = await messagesRepo.AsQueryable()
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAtUtc)
                .ToListAsync(cancellationToken);

            await messagesRepo.AddAsync(new()
            {
                ConversationId = conversationId,
                Role = ChatRole.User,
                Content = prompt,
                CreatedAtUtc = DateTime.UtcNow
            }, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            MessageCreateParamsSystem? system = null;
            if (!string.IsNullOrWhiteSpace(systemPrompt))
            {
                system = systemPrompt!;
            }

            var parameters = new MessageCreateParams
            {
                Model = options.Value.Model,
                MaxTokens = options.Value.MaxTokens,
                System = system,

                Messages = [ ..messages.Select(ToMessageParam).Append(new UserMessageParam
                {
                    Content = prompt
                })]
            };

            var assistantResponse = new StringBuilder();
            await foreach (var streamEvent in client.Messages.CreateStreaming(parameters, cancellationToken))
            {
                if (streamEvent.TryPickContentBlockDelta(out var delta) && delta.Delta.TryPickText(out var textDelta))
                {
                    assistantResponse.Append(textDelta.Text);
                    yield return textDelta.Text;
                }
            }

            if (assistantResponse.Length > 0)
            {
                await messagesRepo.AddAsync(new()
                {
                    ConversationId = conversationId,
                    Role = ChatRole.Assistant,
                    Content = assistantResponse.ToString(),
                    CreatedAtUtc = DateTime.UtcNow
                }, cancellationToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        private static MessageParam ToMessageParam(Models.Entities.Chat.Message message)
        {
            return message.Role == ChatRole.Assistant
                ? new AssistantMessageParam
                {
                    Content = message.Content
                }
                : new UserMessageParam
                {
                    Content = message.Content
                };
        }
    }
}
