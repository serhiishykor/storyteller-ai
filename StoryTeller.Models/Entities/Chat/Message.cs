using StoryTeller.Models.Enums.Chat;

namespace StoryTeller.Models.Entities.Chat
{
    public class Message
    {
        public Guid Id { get; set; }

        public Guid ConversationId { get; set; }

        public Conversation Conversation { get; set; } = null!;

        public ChatRole Role { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        public bool IsCompleted { get; set; } = true;
    }
}
