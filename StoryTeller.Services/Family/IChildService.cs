using StoryTeller.Models.Entities.Family;
using StoryTeller.Models.Enums.Family;

namespace StoryTeller.Services.Family
{
    public interface IChildService
    {
        Task<IReadOnlyList<Child>> GetByParentIdAsync(Guid parentId, CancellationToken cancellationToken = default);
        Task<Child> GetByIdAsync(Guid parentId, Guid childId, CancellationToken cancellationToken = default);
        Task<Child> CreateAsync(Guid parentId, string name, Gender gender, DateOnly birthday, IReadOnlyCollection<string> favoriteTopics, IReadOnlyCollection<string> favoriteCharacters, CancellationToken cancellationToken = default);
        Task<Child> UpdateAsync(Guid parentId, Guid childId, string name, Gender gender, DateOnly birthday, IReadOnlyCollection<string> favoriteTopics, IReadOnlyCollection<string> favoriteCharacters, CancellationToken cancellationToken = default);
    }
}
