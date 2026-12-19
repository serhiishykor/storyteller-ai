using StoryTeller.Models.Enums.Family;

namespace StoryTeller.Models.Entities.Family
{
    public class Child
    {
        public Guid Id { get; set; }
        public Guid ParentId { get; set; }
        public User? Parent { get; set; }
        public string Name { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateOnly Birthday { get; set; }
        public List<string> FavoriteTopics { get; set; } = [];
        public List<string> FavoriteCharacters { get; set; } = [];
    }
}
