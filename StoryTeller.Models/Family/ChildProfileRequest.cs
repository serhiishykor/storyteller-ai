using StoryTeller.Models.Enums.Family;

namespace StoryTeller.Models.Family
{
    public record ChildProfileRequest(string Name, Gender Gender, DateOnly Birthday, List<string> FavoriteTopics, List<string> FavoriteCharacters);
}
