using Anthropic;
using Anthropic.Models.Messages;
using Microsoft.Extensions.Options;
using StoryTeller.Models.Config;

namespace StoryTeller.Llm.Client;

internal sealed class LlmCompletionClient(
    AnthropicClient client,
    IOptions<LLMConfig> options) : ILlmCompletionClient
{
    public async Task<string> CompleteAsync(string prompt, string systemPrompt, CancellationToken cancellationToken = default)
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
}
