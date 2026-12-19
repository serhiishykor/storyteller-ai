namespace StoryTeller.Services.Story
{
    public interface IChunkService
    {
        IReadOnlyList<StoryTextChunk> Split(string text);
    }

    public sealed record StoryTextChunk(int StartPosition, string Content);
}
