namespace StoryTeller.Llm.Client;

public interface ILlmCompletionClient
{
    Task<string> CompleteAsync(string prompt, string systemPrompt, CancellationToken cancellationToken = default);
}
