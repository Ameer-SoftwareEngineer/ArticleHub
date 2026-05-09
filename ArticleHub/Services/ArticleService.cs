using ArticleHub.Data;
using ArticleHub.Models;
using ArticleHub.Services.Interfaces;
using ArticleHub.Shared.DTOs;
using ArticleHub.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ArticleHub.Services
{
    public class ArticleService : IArticleService
    {
        private readonly AppDbContext _db;
        public ArticleService(AppDbContext db) => _db = db;

        // ── GET ALL (paged + filters) ─────────────────────────────────────────────
        public async Task<ApiResponse<Shared.DTOs.PagedResult<ArticleListDto>>> GetAllAsync(
            int page, int pageSize, string? search, int? categoryId, string? tag)
        {
            var query = _db.Articles
                .Include(a => a.Author)
                .Include(a => a.Category)
                .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
                .Include(a => a.Likes)
                .Where(a => a.Status == ArticleStatus.Published)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(a => a.Title.Contains(search) || a.Summary.Contains(search));

            if (categoryId.HasValue)
                query = query.Where(a => a.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(tag))
                query = query.Where(a => a.ArticleTags.Any(at => at.Tag.Slug == tag));

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.PublishedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => MapToListDto(a))
                .ToListAsync();

            return ApiResponse<Shared.DTOs.PagedResult<ArticleListDto>>.Ok(new Shared.DTOs.PagedResult<ArticleListDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
        }

        // ── GET BY SLUG ───────────────────────────────────────────────────────────
        public async Task<ApiResponse<ArticleDetailDto>> GetBySlugAsync(string slug, int? userId)
        {
            var article = await _db.Articles
                .Include(a => a.Author)
                .Include(a => a.Category)
                .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
                .Include(a => a.Likes)
                .Include(a => a.Bookmarks)
                .FirstOrDefaultAsync(a => a.Slug == slug && a.Status == ArticleStatus.Published);

            if (article is null)
                return ApiResponse<ArticleDetailDto>.Fail("Article not found.");

            // increment view
            article.ViewCount++;
            await _db.SaveChangesAsync();

            var dto = MapToDetailDto(article);
            if (userId.HasValue)
            {
                dto.IsLikedByUser = article.Likes.Any(l => l.UserId == userId.Value);
                dto.IsBookmarked = article.Bookmarks.Any(b => b.UserId == userId.Value);
            }
            return ApiResponse<ArticleDetailDto>.Ok(dto);
        }

        // ── CREATE ────────────────────────────────────────────────────────────────
        public async Task<ApiResponse<ArticleDetailDto>> CreateAsync(CreateArticleDto dto, int authorId)
        {
            var slug = await GenerateUniqueSlugAsync(dto.Title);

            var article = new Article
            {
                Title = dto.Title.Trim(),
                Slug = slug,
                Body = dto.Body,
                Summary = dto.Summary.Trim(),
                FeaturedImage = dto.FeaturedImage,
                CategoryId = dto.CategoryId,
                Status = dto.Status,
                MetaTitle = dto.MetaTitle ?? dto.Title,
                MetaDesc = dto.MetaDesc ?? dto.Summary,
                AuthorId = authorId,
                ReadingTime = CalculateReadingTime(dto.Body),
                CreatedAt = DateTime.UtcNow,
                PublishedAt = dto.Status == ArticleStatus.Published ? DateTime.UtcNow : null,
                ScheduledAt = dto.ScheduledAt
            };

            _db.Articles.Add(article);
            await _db.SaveChangesAsync();

            await SyncTagsAsync(article.Id, dto.Tags);
            await _db.SaveChangesAsync();

            return await GetByIdInternalAsync(article.Id);
        }

        // ── UPDATE ────────────────────────────────────────────────────────────────
        public async Task<ApiResponse<ArticleDetailDto>> UpdateAsync(UpdateArticleDto dto, int userId)
        {
            var article = await _db.Articles
                .Include(a => a.ArticleTags)
                .FirstOrDefaultAsync(a => a.Id == dto.Id);

            if (article is null)
                return ApiResponse<ArticleDetailDto>.Fail("Article not found.");

            if (article.AuthorId != userId)
                return ApiResponse<ArticleDetailDto>.Fail("Unauthorized.");

            article.Title = dto.Title.Trim();
            article.Body = dto.Body;
            article.Summary = dto.Summary.Trim();
            article.FeaturedImage = dto.FeaturedImage;
            article.CategoryId = dto.CategoryId;
            article.Status = dto.Status;
            article.MetaTitle = dto.MetaTitle ?? dto.Title;
            article.MetaDesc = dto.MetaDesc ?? dto.Summary;
            article.ReadingTime = CalculateReadingTime(dto.Body);
            article.UpdatedAt = DateTime.UtcNow;

            if (dto.Status == ArticleStatus.Published && article.PublishedAt is null)
                article.PublishedAt = DateTime.UtcNow;

            _db.ArticleTags.RemoveRange(article.ArticleTags);
            await _db.SaveChangesAsync();
            await SyncTagsAsync(article.Id, dto.Tags);
            await _db.SaveChangesAsync();

            return await GetByIdInternalAsync(article.Id);
        }

        // ── DELETE ────────────────────────────────────────────────────────────────
        public async Task<ApiResponse<bool>> DeleteAsync(int id, int userId, string userRole)
        {
            var article = await _db.Articles.FindAsync(id);
            if (article is null) return ApiResponse<bool>.Fail("Article not found.");

            if (article.AuthorId != userId && userRole != "Admin")
                return ApiResponse<bool>.Fail("Unauthorized.");

            _db.Articles.Remove(article);
            await _db.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Article deleted.");
        }

        // ── TOGGLE LIKE ───────────────────────────────────────────────────────────
        public async Task<ApiResponse<bool>> ToggleLikeAsync(int articleId, int userId)
        {
            var like = await _db.Likes.FirstOrDefaultAsync(l => l.ArticleId == articleId && l.UserId == userId);
            if (like is null)
            {
                _db.Likes.Add(new Like { ArticleId = articleId, UserId = userId });
                await _db.SaveChangesAsync();
                return ApiResponse<bool>.Ok(true, "Liked.");
            }
            _db.Likes.Remove(like);
            await _db.SaveChangesAsync();
            return ApiResponse<bool>.Ok(false, "Unliked.");
        }

        // ── TOGGLE BOOKMARK ───────────────────────────────────────────────────────
        public async Task<ApiResponse<bool>> ToggleBookmarkAsync(int articleId, int userId)
        {
            var bookmark = await _db.Bookmarks.FirstOrDefaultAsync(b => b.ArticleId == articleId && b.UserId == userId);
            if (bookmark is null)
            {
                _db.Bookmarks.Add(new Bookmark { ArticleId = articleId, UserId = userId });
                await _db.SaveChangesAsync();
                return ApiResponse<bool>.Ok(true, "Bookmarked.");
            }
            _db.Bookmarks.Remove(bookmark);
            await _db.SaveChangesAsync();
            return ApiResponse<bool>.Ok(false, "Removed bookmark.");
        }

        // ── TRENDING ──────────────────────────────────────────────────────────────
        public async Task<ApiResponse<List<ArticleListDto>>> GetTrendingAsync(int count = 5)
        {
            var since = DateTime.UtcNow.AddDays(-7);
            var items = await _db.Articles
                .Include(a => a.Author).Include(a => a.Category)
                .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
                .Include(a => a.Likes)
                .Where(a => a.Status == ArticleStatus.Published && a.PublishedAt >= since)
                .OrderByDescending(a => a.ViewCount + a.Likes.Count * 3)
                .Take(count)
                .Select(a => MapToListDto(a))
                .ToListAsync();

            return ApiResponse<List<ArticleListDto>>.Ok(items);
        }

        // ── BY AUTHOR ─────────────────────────────────────────────────────────────
        public async Task<ApiResponse<List<ArticleListDto>>> GetByAuthorAsync(int authorId)
        {
            var items = await _db.Articles
                .Include(a => a.Author).Include(a => a.Category)
                .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
                .Include(a => a.Likes)
                .Where(a => a.AuthorId == authorId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => MapToListDto(a))
                .ToListAsync();

            return ApiResponse<List<ArticleListDto>>.Ok(items);
        }

        // ── HELPERS ───────────────────────────────────────────────────────────────
        private async Task<ApiResponse<ArticleDetailDto>> GetByIdInternalAsync(int id)
        {
            var a = await _db.Articles
                .Include(x => x.Author).Include(x => x.Category)
                .Include(x => x.ArticleTags).ThenInclude(at => at.Tag)
                .Include(x => x.Likes).Include(x => x.Bookmarks)
                .FirstOrDefaultAsync(x => x.Id == id);

            return a is null
                ? ApiResponse<ArticleDetailDto>.Fail("Not found.")
                : ApiResponse<ArticleDetailDto>.Ok(MapToDetailDto(a));
        }

        private async Task SyncTagsAsync(int articleId, List<string> tagNames)
        {
            foreach (var name in tagNames.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct())
            {
                var slug = name.ToLower().Replace(" ", "-");
                var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Slug == slug)
                           ?? new Tag { Name = name.Trim(), Slug = slug };

                if (tag.Id == 0) { _db.Tags.Add(tag); await _db.SaveChangesAsync(); }

                if (!await _db.ArticleTags.AnyAsync(at => at.ArticleId == articleId && at.TagId == tag.Id))
                    _db.ArticleTags.Add(new ArticleTag { ArticleId = articleId, TagId = tag.Id });
            }
        }

        private async Task<string> GenerateUniqueSlugAsync(string title)
        {
            var slug = title.ToLower()
                .Replace(" ", "-")
                .Replace(".", "")
                .Replace(",", "")
                .Replace("'", "");

            var final = slug;
            var i = 1;
            while (await _db.Articles.AnyAsync(a => a.Slug == final))
                final = $"{slug}-{i++}";

            return final;
        }

        private static int CalculateReadingTime(string body)
        {
            var words = body.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            return Math.Max(1, (int)Math.Ceiling(words / 200.0));
        }

        private static ArticleListDto MapToListDto(Article a) => new()
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            Summary = a.Summary,
            FeaturedImage = a.FeaturedImage,
            AuthorName = a.Author.FullName,
            CategoryName = a.Category.Name,
            PublishedAt = a.PublishedAt ?? a.CreatedAt,
            ViewCount = a.ViewCount,
            LikeCount = a.Likes.Count,
            ReadingTime = a.ReadingTime,
            Status = a.Status,
            Tags = a.ArticleTags.Select(at => at.Tag.Name).ToList()
        };

        private static ArticleDetailDto MapToDetailDto(Article a) => new()
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            Summary = a.Summary,
            Body = a.Body,
            FeaturedImage = a.FeaturedImage,
            AuthorName = a.Author.FullName,
            CategoryName = a.Category.Name,
            PublishedAt = a.PublishedAt ?? a.CreatedAt,
            ViewCount = a.ViewCount,
            LikeCount = a.Likes.Count,
            ReadingTime = a.ReadingTime,
            Status = a.Status,
            Tags = a.ArticleTags.Select(at => at.Tag.Name).ToList(),
            MetaTitle = a.MetaTitle ?? a.Title,
            MetaDesc = a.MetaDesc ?? a.Summary
        };
    }
}
