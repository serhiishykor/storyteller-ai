using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using StoryTeller.Database.Infrastructure;
using StoryTeller.Models.Entities.Family;

namespace StoryTeller.Services.Family
{
    public class UserService(IUnitOfWork unitOfWork) : IUserService
    {
        private readonly IRepository<User> users = unitOfWork.Repository<User>();

        public async Task<User> RegisterAsync(string name, string email, string password, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = NormalizeEmail(email);
            if (await users.AsQueryable().AnyAsync(x => x.Email == normalizedEmail, cancellationToken))
                throw new InvalidOperationException("An account with this email already exists.");

            var user = new User { Id = Guid.NewGuid(), Name = name.Trim(), Email = normalizedEmail, PasswordHash = HashPassword(password) };
            await users.AddAsync(user, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return user;
        }

        public async Task<User> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            var user = await users.AsQueryable().SingleOrDefaultAsync(x => x.Email == NormalizeEmail(email), cancellationToken);
            if (user is null || !VerifyPassword(password, user.PasswordHash))
                throw new UnauthorizedAccessException("Email or password is incorrect.");
            return user;
        }

        public async Task<User> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
            await users.AsQueryable().SingleOrDefaultAsync(x => x.Id == userId, cancellationToken)
            ?? throw new KeyNotFoundException("User was not found.");

        public async Task<User> UpdateProfileAsync(Guid userId, string name, string email, string? password, CancellationToken cancellationToken = default)
        {
            var user = await GetByIdAsync(userId, cancellationToken);
            var normalizedEmail = NormalizeEmail(email);
            if (await users.AsQueryable().AnyAsync(x => x.Id != userId && x.Email == normalizedEmail, cancellationToken))
                throw new InvalidOperationException("An account with this email already exists.");

            user.Name = name.Trim();
            user.Email = normalizedEmail;
            if (!string.IsNullOrWhiteSpace(password)) user.PasswordHash = HashPassword(password);
            users.Update(user);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return user;
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210_000, HashAlgorithmName.SHA256, 32);
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string passwordHash)
        {
            var parts = passwordHash.Split('.');
            if (parts.Length != 2) return false;
            try
            {
                var salt = Convert.FromBase64String(parts[0]);
                var expected = Convert.FromBase64String(parts[1]);
                var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210_000, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException) { return false; }
        }
    }
}
