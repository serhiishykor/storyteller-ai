namespace StoryTeller.Models.Chat
{
    public class ChatRequest
    {
        public Guid ConversationId { get; set; }

        public string Prompt { get; set; } = string.Empty;

    }
}
