using StoryTeller.Models.Enums.Family;

namespace StoryTeller.Models.Family
{
    public record ChildProfileResponse(Guid Id, string Name, Gender Gender, DateOnly Birthday, List<string> FavoriteTopics, List<string> FavoriteCharacters);
}
