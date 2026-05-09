using ArticleHub.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace ArticleHub.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Article> Articles => Set<Article>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<ArticleTag> ArticleTags => Set<ArticleTag>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Like> Likes => Set<Like>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // ── ArticleTag composite key ──
            mb.Entity<ArticleTag>()
              .HasKey(at => new { at.ArticleId, at.TagId });

            // ── Like unique constraint ──
            mb.Entity<Like>()
              .HasIndex(l => new { l.UserId, l.ArticleId })
              .IsUnique();

            // ── Bookmark unique constraint ──
            mb.Entity<Bookmark>()
              .HasIndex(b => new { b.UserId, b.ArticleId })
              .IsUnique();

            // ── Article slug unique ──
            mb.Entity<Article>()
              .HasIndex(a => a.Slug)
              .IsUnique();

            // ── Avoid cascade delete cycles ──
            mb.Entity<Article>()
              .HasOne(a => a.Author)
              .WithMany(u => u.Articles)
              .HasForeignKey(a => a.AuthorId)
              .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<Comment>()
              .HasOne(c => c.Author)
              .WithMany(u => u.Comments)
              .HasForeignKey(c => c.AuthorId)
              .OnDelete(DeleteBehavior.Restrict);

            // ── Seed categories ──
            mb.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Technology", Slug = "technology" },
                new Category { Id = 2, Name = ".NET", Slug = "dotnet", ParentId = 1 },
                new Category { Id = 3, Name = "Finance", Slug = "finance" },
                new Category { Id = 4, Name = "General", Slug = "general" }
            );
        }
    }
}
