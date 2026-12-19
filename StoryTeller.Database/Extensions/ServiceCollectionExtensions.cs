using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using StoryTeller.Database.Infrastructure;
using Pgvector.EntityFrameworkCore;

namespace StoryTeller.Extensions
{
    public static partial class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Postgres")
                ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

            services.AddDbContext<DatabaseContext>(options =>
            {
                options.UseNpgsql(connectionString, postgres => postgres.UseVector());
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
