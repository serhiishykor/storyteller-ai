namespace StoryTeller.Models.Entities.Chat
{
    public class Conversation
    {
        public Guid Id { get; set; }

        public int UserId { get; set; }

        public string? Title { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public ICollection<Message> Messages { get; set; } = [];
    }
}
