namespace StoryTeller.Llm.Client
{
    public interface ILlmClient
    {
        IAsyncEnumerable<string> StreamAsync(Guid conversationId, string prompt, string? systemPrompt = null, bool enableTools = false, CancellationToken cancellationToken = default);
        Task<string> CompleteStoryAsync(string prompt, string systemPrompt, CancellationToken cancellationToken = default);
    }
}
