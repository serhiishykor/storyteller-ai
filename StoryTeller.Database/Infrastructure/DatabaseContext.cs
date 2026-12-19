using Microsoft.EntityFrameworkCore;
using StoryTeller.Models.Entities.Chat;
using StoryTeller.Models.Entities.Family;
using StoryTeller.Models.Entities.Character;
using StoryTeller.Models.Entities.Story;
using Pgvector.EntityFrameworkCore;

namespace StoryTeller.Database.Infrastructure
{
    internal class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.HasPostgresExtension("vector");

            builder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.Email).IsUnique();
                entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
                entity.Property(x => x.PasswordHash).IsRequired();
            });

            builder.Entity<Child>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
                entity.HasIndex(x => x.ParentId);
                entity.HasOne(x => x.Parent).WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Cascade);
                entity.Property(x => x.FavoriteTopics).HasConversion(
                    x => string.Join("|", x),
                    x => x.Length == 0 ? new List<string>() : x.Split('|').ToList());
                entity.Property(x => x.FavoriteCharacters).HasConversion(
                    x => string.Join("|", x),
                    x => x.Length == 0 ? new List<string>() : x.Split('|').ToList());
            });

            builder.Entity<StoryCharacter>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.OwnerId);
                entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Type).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Icon).HasMaxLength(32).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(2000).IsRequired();
                entity.HasOne<User>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Story>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.OwnerId);
                entity.HasIndex(x => x.ChildId);
                entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(4000).IsRequired();
                entity.Property(x => x.DescriptionEmbedding).HasColumnType("vector(768)");
                entity.Property(x => x.CharacterIds).HasConversion(
                    x => string.Join("|", x),
                    x => x.Length == 0 ? new List<Guid>() : x.Split('|').Select(Guid.Parse).ToList());
                entity.HasOne<User>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Child>().WithMany().HasForeignKey(x => x.ChildId).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(x => x.Chunks).WithOne(x => x.Story).HasForeignKey(x => x.StoryId).OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<StoryChunk>(entity =>
            {
                entity.ToTable("StoryChunks");
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => new { x.StoryId, x.ChunkIndex }).IsUnique();
                entity.Property(x => x.Content).IsRequired();
                entity.Property(x => x.ContentEmbedding).HasColumnType("vector(768)");
            });

            builder.Entity<Conversation>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasMany(x => x.Messages)
                    .WithOne(x => x.Conversation)
                    .HasForeignKey(x => x.ConversationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Message>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Content);

                entity.HasIndex(x => x.ConversationId);

                entity.HasIndex(x => x.CreatedAtUtc);
            });
        }
    }
}
