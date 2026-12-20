using StoryEntity = StoryTeller.Models.Entities.Story.Story;

namespace StoryTeller.Services.Tools.Story;

public sealed record StoryDraftMetadata(
    Guid ChildId,
    Guid? StoryId,
    string Name,
    string Description,
    IReadOnlyCollection<Guid> CharacterIds);

public sealed class StoryDraftContext
{
    private readonly HashSet<Guid> characterIds = [];
    private readonly List<string> toolMessages = [];

    public Guid OwnerId { get; private set; }
    public Guid ChildId { get; private set; }
    public Guid? StoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsInitialized { get; private set; }
    public bool ResponseIsDraft { get; private set; } = true;
    public IReadOnlyList<string> ToolMessages => toolMessages;

    public void Initialize(Guid ownerId, Guid childId, string name, IEnumerable<Guid> selectedCharacterIds, StoryEntity? story)
    {
        OwnerId = ownerId;
        ChildId = childId;
        Name = name;
        StoryId = null;
        Description = string.Empty;
        characterIds.Clear();
        characterIds.UnionWith(selectedCharacterIds);
        IsInitialized = true;
        ResponseIsDraft = true;
        toolMessages.Clear();

        if (story is null)
        {
            return;
        }

        if (story.OwnerId != ownerId || story.ChildId != childId)
        {
            throw new ArgumentException("The selected story does not belong to the active child profile.", nameof(story));
        }

        StoryId = story.Id;
        Name = story.Name;
        Description = story.Description;
        characterIds.UnionWith(story.CharacterIds);
    }

    public void EnsureOwner(Guid ownerId)
    {
        if (!IsInitialized || ownerId != OwnerId)
        {
            throw new InvalidOperationException("Story tools are not available for this request.");
        }
    }

    public void LoadStory(StoryEntity story)
    {
        if (story.OwnerId != OwnerId || story.ChildId != ChildId)
        {
            throw new ArgumentException("The selected story does not belong to the active child profile.", nameof(story));
        }

        if (StoryId != story.Id)
        {
            characterIds.Clear();
            characterIds.UnionWith(story.CharacterIds);
        }

        StoryId = story.Id;
        Name = story.Name;
        Description = story.Description;
    }

    public bool AddCharacter(Guid characterId) => characterIds.Add(characterId);

    public void AddToolMessage(string message) => toolMessages.Add(message);

    public void MarkConversationResponse() => ResponseIsDraft = false;

    public void MarkDraftResponse() => ResponseIsDraft = true;

    public StoryDraftMetadata GetMetadata() => new(ChildId, StoryId, Name, Description, characterIds.ToArray());
}
