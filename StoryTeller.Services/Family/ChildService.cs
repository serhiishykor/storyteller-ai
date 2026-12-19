using Microsoft.EntityFrameworkCore;
using StoryTeller.Database.Infrastructure;
using StoryTeller.Models.Entities.Family;
using StoryTeller.Models.Enums.Family;

namespace StoryTeller.Services.Family
{
    public class ChildService(IUnitOfWork unitOfWork) : IChildService
    {
        private readonly IRepository<Child> children = unitOfWork.Repository<Child>();

        public async Task<IReadOnlyList<Child>> GetByParentIdAsync(Guid parentId, CancellationToken cancellationToken = default) =>
            await children.AsQueryable().Where(x => x.ParentId == parentId).OrderBy(x => x.Name).ToListAsync(cancellationToken);

        public async Task<Child> GetByIdAsync(Guid parentId, Guid childId, CancellationToken cancellationToken = default) =>
            await children.AsQueryable().SingleOrDefaultAsync(x => x.Id == childId && x.ParentId == parentId, cancellationToken)
            ?? throw new KeyNotFoundException("Child was not found.");

        public async Task<Child> CreateAsync(Guid parentId, string name, Gender gender, DateOnly birthday, IReadOnlyCollection<string> favoriteTopics, IReadOnlyCollection<string> favoriteCharacters, CancellationToken cancellationToken = default)
        {
            var child = new Child { Id = Guid.NewGuid(), ParentId = parentId };
            Apply(child, name, gender, birthday, favoriteTopics, favoriteCharacters);
            await children.AddAsync(child, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return child;
        }

        public async Task<Child> UpdateAsync(Guid parentId, Guid childId, string name, Gender gender, DateOnly birthday, IReadOnlyCollection<string> favoriteTopics, IReadOnlyCollection<string> favoriteCharacters, CancellationToken cancellationToken = default)
        {
            var child = await GetByIdAsync(parentId, childId, cancellationToken);
            Apply(child, name, gender, birthday, favoriteTopics, favoriteCharacters);
            children.Update(child);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return child;
        }

        private static void Apply(Child child, string name, Gender gender, DateOnly birthday, IReadOnlyCollection<string> topics, IReadOnlyCollection<string> characters)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
            if (birthday > DateOnly.FromDateTime(DateTime.UtcNow)) throw new ArgumentException("Birthday cannot be in the future.", nameof(birthday));
            child.Name = name.Trim();
            child.Gender = gender;
            child.Birthday = birthday;
            child.FavoriteTopics = Clean(topics);
            child.FavoriteCharacters = Clean(characters);
        }

        private static List<string> Clean(IEnumerable<string> values) => values.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }
}
