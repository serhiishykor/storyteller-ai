using Pgvector;

namespace StoryTeller.Llm.Embedding
{
    public interface IEmbeddingService
    {
        Task<Vector?> GenrateEmbeddingAsync(string text, CancellationToken cancellationToken = default);
    }
}
