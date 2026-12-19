namespace StoryTeller.Llm.Embedding
{
    public interface IChunkService
    {
        IReadOnlyList<StoryTextChunk> Split(string text);
    }

    public sealed record StoryTextChunk(int StartPosition, string Content);
}
