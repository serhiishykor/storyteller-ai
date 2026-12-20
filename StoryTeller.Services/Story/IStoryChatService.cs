namespace StoryTeller.Services.Story
{
    public interface IStoryChatService
    {
        IAsyncEnumerable<string> StreamAsync(
            Guid ownerId,
            Guid conversationId,
            Guid childId,
            IReadOnlyCollection<Guid> characterIds,
            string storyTitle,
            string request,
            Guid? storyId = null,
            CancellationToken cancellationToken = default);
    }
}
