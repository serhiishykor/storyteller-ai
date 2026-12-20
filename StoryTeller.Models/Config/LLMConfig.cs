namespace StoryTeller.Models.Config
{
    public class LLMConfig
    {
        public string BaseUrl { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public string ApiKey { get; set; } = string.Empty;

        public int MaxTokens { get; set; }

        public int MaxToolRounds { get; set; } = 10;

        public EmbeddingConfig Embeddings { get; set; } = new();
    }

    public class EmbeddingConfig
    {
        public string BaseUrl { get; set; } = string.Empty;

        public string ApiKey { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int Dimension { get; set; }
    }
}
