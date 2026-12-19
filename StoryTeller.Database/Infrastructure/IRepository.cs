namespace StoryTeller.Database.Infrastructure
{
    public interface IRepository<T> where T: class
    {
        public IQueryable<T> AsQueryable();

        public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

        public T Update(T entity);

        public void Delete(T entity);
    }
}