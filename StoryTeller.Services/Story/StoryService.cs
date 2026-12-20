using Microsoft.EntityFrameworkCore;
using StoryTeller.Database.Infrastructure;
using StoryTeller.Llm.Embedding;
using StoryTeller.Models.Entities.Character;
using StoryTeller.Models.Entities.Family;
using StoryTeller.Models.Entities.Story;
using Pgvector.EntityFrameworkCore;

namespace StoryTeller.Services.Story
{
    public class StoryService(IUnitOfWork unitOfWork, IChunkService chunkService, IEmbeddingService embeddingService) : IStoryService
    {
        private readonly IRepository<Models.Entities.Story.Story> stories = unitOfWork.Repository<Models.Entities.Story.Story>();
        private readonly IRepository<Child> children = unitOfWork.Repository<Child>();
        private readonly IRepository<StoryCharacter> characters = unitOfWork.Repository<StoryCharacter>();

        public async Task<IReadOnlyList<Models.Entities.Story.Story>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default) =>
            await stories.AsQueryable().Include(x => x.Chunks).Where(x => x.OwnerId == ownerId).OrderByDescending(x => x.UpdatedAtUtc).ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Models.Entities.Story.Story>> GetByOwnerAndChildIdAsync(Guid ownerId, Guid childId, CancellationToken cancellationToken = default) =>
            await stories.AsQueryable().Where(x => x.OwnerId == ownerId && x.ChildId == childId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<StorySearchMatch>> SearchByOwnerAndChildAsync(Guid ownerId, Guid childId, string query, CancellationToken cancellationToken = default)
        {
            var normalizedQuery = query.Trim();
            if (normalizedQuery.Length == 0) return [];

            var scopedStories = stories.AsQueryable().Where(x => x.OwnerId == ownerId && x.ChildId == childId);
            var titleMatches = await scopedStories
                .Where(x => x.Name.ToLower().Contains(normalizedQuery.ToLower()))
                .Select(x => new StorySearchMatch(x.Id, x.Name, x.Description, x.CreatedAtUtc, "title", -1))
                .Take(5)
                .ToListAsync(cancellationToken);

            var embedding = await embeddingService.GenrateEmbeddingAsync(normalizedQuery, cancellationToken);
            if (embedding is null) return titleMatches;

            var descriptionMatches = await scopedStories
                .Where(x => x.DescriptionEmbedding != null)
                .OrderBy(x => x.DescriptionEmbedding!.CosineDistance(embedding))
                .Take(5)
                .Select(x => new { Match = new StorySearchMatch(x.Id, x.Name, x.Description, x.CreatedAtUtc, x.Description, x.DescriptionEmbedding!.CosineDistance(embedding)), Distance = x.DescriptionEmbedding!.CosineDistance(embedding) })
                .ToListAsync(cancellationToken);

            var chunkMatches = await scopedStories
                .SelectMany(x => x.Chunks.Where(chunk => chunk.ContentEmbedding != null)
                    .Select(chunk => new
                    {
                        StoryId = x.Id,
                        x.Name,
                        x.Description,
                        x.CreatedAtUtc,
                        chunk.Content,
                        Distance = chunk.ContentEmbedding!.CosineDistance(embedding)
                    }))
                .OrderBy(x => x.Distance)
                .Take(20)
                .Select(x => new StorySearchMatch(x.StoryId, x.Name, x.Description, x.CreatedAtUtc, x.Content, x.Distance))
                .ToListAsync(cancellationToken);

            return titleMatches.Concat(descriptionMatches.Select(x => x.Match)).Concat(chunkMatches)
                .GroupBy(match => match.Id)
                .Select(group => group.OrderBy(match => match.Score).First())
                .OrderBy(match => match.Score)
                .Take(5)
                .ToArray();
        }

        public async Task<Models.Entities.Story.Story> GetByIdAsync(Guid ownerId, Guid id, CancellationToken cancellationToken = default) =>
            await stories.AsQueryable().Include(x => x.Chunks).SingleOrDefaultAsync(x => x.Id == id && x.OwnerId == ownerId, cancellationToken)
            ?? throw new KeyNotFoundException("Story was not found.");

        public async Task<Models.Entities.Story.Story> CreateAsync(Guid ownerId, Guid childId, IReadOnlyCollection<Guid> characterIds, string name, string description, string content, CancellationToken cancellationToken = default)
        {
            await ValidateReferences(ownerId, childId, characterIds, cancellationToken);
            var now = DateTime.UtcNow;
            var story = new Models.Entities.Story.Story { Id = Guid.NewGuid(), OwnerId = ownerId, CreatedAtUtc = now, UpdatedAtUtc = now };
            await ApplyAsync(story, childId, characterIds, name, description, content, cancellationToken);
            await stories.AddAsync(story, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return story;
        }

        public async Task<Models.Entities.Story.Story> UpdateAsync(Guid ownerId, Guid id, Guid childId, IReadOnlyCollection<Guid> characterIds, string name, string description, string content, CancellationToken cancellationToken = default)
        {
            var story = await GetByIdAsync(ownerId, id, cancellationToken);
            await ValidateReferences(ownerId, childId, characterIds, cancellationToken);
            await ApplyAsync(story, childId, characterIds, name, description, content, cancellationToken);
            story.UpdatedAtUtc = DateTime.UtcNow;
            stories.Update(story);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return story;
        }

        private async Task ValidateReferences(Guid ownerId, Guid childId, IReadOnlyCollection<Guid> characterIds, CancellationToken cancellationToken)
        {
            if (!await children.AsQueryable().AnyAsync(x => x.Id == childId && x.ParentId == ownerId, cancellationToken))
                throw new ArgumentException("Choose one of your child profiles.", nameof(childId));

            var uniqueIds = characterIds.Distinct().ToList();
            var count = await characters.AsQueryable().CountAsync(x => x.OwnerId == ownerId && uniqueIds.Contains(x.Id), cancellationToken);
            if (count != uniqueIds.Count) throw new ArgumentException("One or more selected characters were not found.", nameof(characterIds));
        }

        private async Task ApplyAsync(Models.Entities.Story.Story story, Guid childId, IReadOnlyCollection<Guid> characterIds, string name, string description, string content, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Story name is required.", nameof(name));
            if (name.Trim().Length > 160) throw new ArgumentException("Story name must be 160 characters or fewer.", nameof(name));
            if (description.Length > 4000) throw new ArgumentException("Description must be 4000 characters or fewer.", nameof(description));
            if (content is null) throw new ArgumentNullException(nameof(content));
            story.ChildId = childId;
            story.CharacterIds = characterIds.Distinct().ToList();
            story.Name = name.Trim();
            story.Description = description.Trim();
            story.DescriptionEmbedding = await embeddingService.GenrateEmbeddingAsync(story.Description, cancellationToken);

            story.Chunks.Clear();
            var chunkIndex = 0;
            foreach (var chunk in chunkService.Split(content))
            {
                story.Chunks.Add(new StoryChunk
                {
                    Id = Guid.NewGuid(),
                    StoryId = story.Id,
                    ChunkIndex = chunkIndex++,
                    StartPosition = chunk.StartPosition,
                    Content = chunk.Content,
                    ContentEmbedding = await embeddingService.GenrateEmbeddingAsync(chunk.Content, cancellationToken)
                });
            }
        }
    }
}
