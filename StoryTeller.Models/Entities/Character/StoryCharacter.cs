namespace StoryTeller.Models.Entities.Character
{
    using Pgvector;
    using System.ComponentModel.DataAnnotations.Schema;

    public class StoryCharacter
    {
        public Guid Id { get; set; }
        public Guid OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "vector(768)")]
        public Vector? DescriptionEmbedding { get; set; }
    }
}
