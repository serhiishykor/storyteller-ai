using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Pgvector;
using StoryTeller.Models.Config;

namespace StoryTeller.Services.Embedding
{
    internal sealed class OllamaEmbeddingService(
        HttpClient httpClient,
        IOptions<LLMConfig> options) : IEmbeddingService
    {
        public async Task<Vector?> GenrateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            var config = options.Value.Embeddings;

            var endpoint = new Uri(new Uri(config.BaseUrl, UriKind.Absolute), "/api/embed");

            var request = new
            {
                model = config.Model,
                input = text
            };

            var response = await httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException("The embedding provider returned an empty response.");

            var embedding = result.Embeddings.SingleOrDefault()
                ?? throw new InvalidOperationException("The embedding provider returned no embedding.");

            if (embedding.Length != config.Dimension)
            {
                throw new InvalidOperationException($"Expected a {config.Dimension}-dimension embedding, but received {embedding.Length} dimensions.");
            }

            return new Vector(embedding);
        }

        private sealed record EmbeddingResponse
        {
            public List<float[]> Embeddings { get; init; } = [];
        }
    }
}
