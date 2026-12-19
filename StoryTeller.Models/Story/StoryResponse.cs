namespace StoryTeller.Models.Story
{
    public record StoryResponse(Guid Id, Guid ChildId, List<Guid> CharacterIds, string Name, string Description, string Content, DateTime CreatedAtUtc, DateTime UpdatedAtUtc);
}
