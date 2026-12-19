namespace StoryTeller.Models.Entities.Story
{
    using Pgvector;
    using System.ComponentModel.DataAnnotations.Schema;

    public class StoryChunk
    {
        public Guid Id { get; set; }
        public Guid StoryId { get; set; }
        public Story Story { get; set; } = null!;
        public int ChunkIndex { get; set; }
        public int StartPosition { get; set; }
        public string Content { get; set; } = string.Empty;

        [Column(TypeName = "vector(768)")]
        public Vector? ContentEmbedding { get; set; }
    }
}
