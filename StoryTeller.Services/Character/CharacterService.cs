using Microsoft.EntityFrameworkCore;
using StoryTeller.Database.Infrastructure;
using StoryTeller.Models.Entities.Character;
using StoryTeller.Services.Embedding;

namespace StoryTeller.Services.Character
{
    public class CharacterService(IUnitOfWork unitOfWork, IEmbeddingService embeddingService) : ICharacterService
    {
        private readonly IRepository<StoryCharacter> characters = unitOfWork.Repository<StoryCharacter>();

        public async Task<IReadOnlyList<StoryCharacter>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default) =>
            await characters.AsQueryable().Where(x => x.OwnerId == ownerId).OrderBy(x => x.Name).ToListAsync(cancellationToken);

        public async Task<StoryCharacter> GetByIdAsync(Guid ownerId, Guid characterId, CancellationToken cancellationToken = default) =>
            await characters.AsQueryable().SingleOrDefaultAsync(x => x.Id == characterId && x.OwnerId == ownerId, cancellationToken)
            ?? throw new KeyNotFoundException("Character was not found.");

        public async Task<StoryCharacter> CreateAsync(Guid ownerId, string name, string type, string icon, string description, CancellationToken cancellationToken = default)
        {
            var character = new StoryCharacter { Id = Guid.NewGuid(), OwnerId = ownerId };
            Apply(character, name, type, icon, description);
            character.DescriptionEmbedding = await embeddingService.GenrateEmbeddingAsync(character.Description, cancellationToken);
            await characters.AddAsync(character, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return character;
        }

        public async Task<StoryCharacter> UpdateAsync(Guid ownerId, Guid characterId, string name, string type, string icon, string description, CancellationToken cancellationToken = default)
        {
            var character = await GetByIdAsync(ownerId, characterId, cancellationToken);
            Apply(character, name, type, icon, description);
            character.DescriptionEmbedding = await embeddingService.GenrateEmbeddingAsync(character.Description, cancellationToken);
            characters.Update(character);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return character;
        }

        private static void Apply(StoryCharacter character, string name, string type, string icon, string description)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
            if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Type is required.", nameof(type));
            if (string.IsNullOrWhiteSpace(icon)) throw new ArgumentException("Choose an icon.", nameof(icon));
            if (description.Length > 2000) throw new ArgumentException("Description must be 2000 characters or fewer.", nameof(description));
            character.Name = name.Trim();
            character.Type = type.Trim();
            character.Icon = icon.Trim();
            character.Description = description.Trim();
        }
    }
}
