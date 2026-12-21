using System.Runtime.CompilerServices;
using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StoryTeller.Database.Infrastructure;
using StoryTeller.Llm.Tools;
using StoryTeller.Models.Config;
using StoryTeller.Models.Enums.Chat;

namespace StoryTeller.Llm.Client;

internal sealed class LlmClient(
    AnthropicClient client,
    IOptions<LLMConfig> options,
    IUnitOfWork unitOfWork,
    ToolsRepository toolsRepository) : ILlmClient
{
    public async Task<string> CompleteStoryAsync(string prompt, string systemPrompt, CancellationToken cancellationToken = default)
    {
        var response = await client.Messages.Create(new MessageCreateParams
        {
            Model = options.Value.Model,
            MaxTokens = Math.Min(options.Value.MaxTokens, 1200),
            System = systemPrompt,
            Messages = [new UserMessageParam { Content = prompt }]
        }, cancellationToken);

        var text = new System.Text.StringBuilder();
        foreach (var block in response.Content)
        {
            if (block.TryPickText(out var textBlock)) text.Append(textBlock.Text);
        }

        if (text.Length == 0) throw new InvalidOperationException("The model returned an empty story summary.");
        return text.ToString().Trim();
    }

    public async IAsyncEnumerable<string> StreamAsync(
        Guid conversationId,
        string prompt,
        string? systemPrompt = null,
        bool enableTools = false,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var conversationsRepo = unitOfWork.Repository<Models.Entities.Chat.Conversation>();
        var messagesRepo = unitOfWork.Repository<Models.Entities.Chat.Message>();
        var conversation = await conversationsRepo.AsQueryable()
            .FirstOrDefaultAsync(c => c.Id == conversationId, cancellationToken);

        if (conversation is null)
        {
            conversation = new() { Id = conversationId, CreatedAtUtc = DateTime.UtcNow };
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
            system = systemPrompt;
        }
        var requestMessages = messages.Select(ToMessageParam).ToList();
        requestMessages.Add(new UserMessageParam { Content = prompt });
        var definitions = enableTools ? toolsRepository.GetDefinitions().Select(ToAnthropicTool).ToList() : [];

        if (definitions.Count == 0)
        {
            var streamedText = new System.Text.StringBuilder();
            await foreach (var streamEvent in client.Messages.CreateStreaming(new MessageCreateParams
            {
                Model = options.Value.Model,
                MaxTokens = options.Value.MaxTokens,
                System = system,
                Messages = requestMessages
            }, cancellationToken))
            {
                if (streamEvent.TryPickContentBlockDelta(out var delta) && delta.Delta.TryPickText(out var textDelta))
                {
                    streamedText.Append(textDelta.Text);
                    yield return textDelta.Text;
                }
            }

            if (streamedText.Length > 0)
            {
                await messagesRepo.AddAsync(new()
                {
                    ConversationId = conversationId,
                    Role = ChatRole.Assistant,
                    Content = streamedText.ToString(),
                    CreatedAtUtc = DateTime.UtcNow
                }, cancellationToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            yield break;
        }

        var toolRound = 0;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var response = await client.Messages.Create(new MessageCreateParams
            {
                Model = options.Value.Model,
                MaxTokens = options.Value.MaxTokens,
                System = system,
                Messages = requestMessages,
                Tools = definitions.Count == 0 ? null : definitions
            }, cancellationToken);

            var assistantBlocks = new List<ContentBlockParam>();
            var toolCalls = new List<ToolCall>();
            var text = new System.Text.StringBuilder();

            foreach (var block in response.Content)
            {
                if (block.TryPickText(out var textBlock))
                {
                    text.Append(textBlock.Text);
                    assistantBlocks.Add(new TextBlockParam { Text = textBlock.Text });
                }
                else if (block.TryPickToolUse(out var toolUse))
                {
                    toolCalls.Add(new ToolCall(toolUse.ID, toolUse.Name, JsonSerializer.SerializeToElement(toolUse.Input)));
                    assistantBlocks.Add(new ToolUseBlockParam
                    {
                        ID = toolUse.ID,
                        Name = toolUse.Name,
                        Input = toolUse.Input
                    });
                }
            }

            if (toolCalls.Count == 0)
            {
                if (assistantBlocks.Count > 0)
                {
                    await messagesRepo.AddAsync(new()
                    {
                        ConversationId = conversationId,
                        Role = ChatRole.Assistant,
                        Content = JsonSerializer.Serialize(assistantBlocks),
                        CreatedAtUtc = DateTime.UtcNow
                    }, cancellationToken);
                    await unitOfWork.SaveChangesAsync(cancellationToken);
                }

                if (text.Length > 0)
                {
                    yield return text.ToString();
                }

                yield break;
            }

            if (++toolRound > options.Value.MaxToolRounds)
            {
                throw new InvalidOperationException($"The model requested tools more than {options.Value.MaxToolRounds} times in one response.");
            }

            await messagesRepo.AddAsync(new()
            {
                ConversationId = conversationId,
                Role = ChatRole.Assistant,
                Content = JsonSerializer.Serialize(assistantBlocks),
                CreatedAtUtc = DateTime.UtcNow
            }, cancellationToken);
            requestMessages.Add(new AssistantMessageParam { Content = assistantBlocks });

            var results = new List<ContentBlockParam>();
            foreach (var call in toolCalls)
            {
                string result;
                try
                {
                    result = await toolsRepository.Get(call.Name).ExecuteAsync(call.Arguments, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch
                {
                    result = "The tool could not complete the request.";
                }
                results.Add(new ToolResultBlockParam { ToolUseID = call.Id, Content = result });
            }

            requestMessages.Add(new UserMessageParam { Content = results });
            await messagesRepo.AddAsync(new()
            {
                ConversationId = conversationId,
                Role = ChatRole.User,
                Content = JsonSerializer.Serialize(results),
                CreatedAtUtc = DateTime.UtcNow
            }, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    private static MessageParam ToMessageParam(Models.Entities.Chat.Message message)
    {
        if (TryDeserializeBlocks(message.Content, out var blocks))
        {
            return message.Role == ChatRole.Assistant
                ? new AssistantMessageParam { Content = blocks }
                : new UserMessageParam { Content = blocks };
        }

        return message.Role == ChatRole.Assistant
            ? new AssistantMessageParam { Content = message.Content }
            : new UserMessageParam { Content = message.Content };
    }

    private static ToolUnion ToAnthropicTool(ToolDefinition definition)
    {
        var json = JsonSerializer.Serialize(new
        {
            name = definition.Name,
            description = definition.Description,
            input_schema = definition.Parameters
        });
        return JsonSerializer.Deserialize<ToolUnion>(json) ?? throw new InvalidOperationException($"Could not create tool definition for {definition.Name}.");
    }

    private static bool TryDeserializeBlocks(string content, out List<ContentBlockParam> blocks)
    {
        blocks = [];
        if (string.IsNullOrWhiteSpace(content) || content[0] != '[')
        {
            return false;
        }

        try
        {
            blocks = JsonSerializer.Deserialize<List<ContentBlockParam>>(content) ?? [];
            return blocks.Count > 0;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
