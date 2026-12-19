namespace StoryTeller.Database.Infrastructure
{
    public interface IUnitOfWork
    {
        public IRepository<T> Repository<T>() where T: class;

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
