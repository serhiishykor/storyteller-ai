using StoryTeller.Models.Entities.Character;

namespace StoryTeller.Services.Character
{
    public interface ICharacterService
    {
        Task<IReadOnlyList<StoryCharacter>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);
        Task<StoryCharacter> GetByIdAsync(Guid ownerId, Guid characterId, CancellationToken cancellationToken = default);
        Task<StoryCharacter> CreateAsync(Guid ownerId, string name, string type, string icon, string description, CancellationToken cancellationToken = default);
        Task<StoryCharacter> UpdateAsync(Guid ownerId, Guid characterId, string name, string type, string icon, string description, CancellationToken cancellationToken = default);
    }
}
