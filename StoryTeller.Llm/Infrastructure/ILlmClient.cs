namespace StoryTeller.Llm.Infrastructure
{
    public interface ILlmClient
    {
        IAsyncEnumerable<string> StreamAsync(Guid conversationId, string prompt, string? systemPrompt = null, CancellationToken cancellationToken = default);
    }
}