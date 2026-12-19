using StoryTeller.Models.Entities.Family;

namespace StoryTeller.Services.Family
{
    public interface IUserService
    {
        Task<User> RegisterAsync(string name, string email, string password, CancellationToken cancellationToken = default);
        Task<User> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<User> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<User> UpdateProfileAsync(Guid userId, string name, string email, string? password, CancellationToken cancellationToken = default);
    }
}
