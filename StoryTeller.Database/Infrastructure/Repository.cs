using Microsoft.EntityFrameworkCore;

namespace StoryTeller.Database.Infrastructure
{
    internal class Repository<T>(DbContext context) : IRepository<T> where T : class
    {
        private readonly DbSet<T> set = context.Set<T>();

        public IQueryable<T> AsQueryable() => set.AsQueryable();

        public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await set.AddAsync(entity, cancellationToken);

            return entity;
        }

        public T Update(T entity)
        {
            set.Update(entity);

            return entity;
        }

        public void Delete(T entity) => set.Remove(entity);
    }
}
