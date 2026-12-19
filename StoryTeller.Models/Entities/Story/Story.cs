namespace StoryTeller.Models.Entities.Story
{
    using Pgvector;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Story
    {
        public Guid Id { get; set; }
        public Guid OwnerId { get; set; }
        public Guid ChildId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<Guid> CharacterIds { get; set; } = [];
        public ICollection<StoryChunk> Chunks { get; set; } = [];

        [Column(TypeName = "vector(768)")]
        public Vector? DescriptionEmbedding { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }

        public string GetContent()
        {
            var orderedChunks = Chunks.OrderBy(x => x.ChunkIndex).ToList();
            if (orderedChunks.Count == 0)
            {
                return string.Empty;
            }

            var content = new System.Text.StringBuilder(orderedChunks[0].Content);
            var previousEnd = orderedChunks[0].StartPosition + orderedChunks[0].Content.Length;
            foreach (var chunk in orderedChunks.Skip(1))
            {
                var overlapLength = Math.Max(0, previousEnd - chunk.StartPosition);
                if (overlapLength < chunk.Content.Length)
                {
                    content.Append(chunk.Content.AsSpan(overlapLength));
                }

                previousEnd = Math.Max(previousEnd, chunk.StartPosition + chunk.Content.Length);
            }

            return content.ToString();
        }
    }
}
