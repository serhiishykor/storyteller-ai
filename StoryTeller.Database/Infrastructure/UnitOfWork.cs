namespace StoryTeller.Database.Infrastructure
{
    internal class UnitOfWork(DatabaseContext context) : IUnitOfWork
    {
        private readonly Dictionary<Type, object> repositories = [];

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (!repositories.TryGetValue(type, out object? value))
            {
                value = new Repository<T>(context);
                repositories[type] = value;
            }

            return (IRepository<T>)value;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}
