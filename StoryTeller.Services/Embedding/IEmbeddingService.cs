using Pgvector;

namespace StoryTeller.Services.Embedding
{
    public interface IEmbeddingService
    {
        Task<Vector?> GenrateEmbeddingAsync(string text, CancellationToken cancellationToken = default);
    }
}
