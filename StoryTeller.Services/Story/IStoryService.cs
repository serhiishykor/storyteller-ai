namespace StoryTeller.Services.Story
{
    public interface IStoryService
    {
        Task<IReadOnlyList<Models.Entities.Story.Story>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);
        Task<Models.Entities.Story.Story> GetByIdAsync(Guid ownerId, Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Models.Entities.Story.Story>> GetByOwnerAndChildIdAsync(Guid ownerId, Guid childId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<StorySearchMatch>> SearchByOwnerAndChildAsync(Guid ownerId, Guid childId, string query, CancellationToken cancellationToken = default);
        Task<Models.Entities.Story.Story> CreateAsync(Guid ownerId, Guid childId, IReadOnlyCollection<Guid> characterIds, string name, string description, string content, CancellationToken cancellationToken = default);
        Task<Models.Entities.Story.Story> UpdateAsync(Guid ownerId, Guid id, Guid childId, IReadOnlyCollection<Guid> characterIds, string name, string description, string content, CancellationToken cancellationToken = default);
    }
}
