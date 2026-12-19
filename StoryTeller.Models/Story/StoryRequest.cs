namespace StoryTeller.Models.Story
{
    public record StoryRequest(Guid ChildId, List<Guid> CharacterIds, string Name, string Description, string Content);
}
