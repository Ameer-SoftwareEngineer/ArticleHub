using ArticleHub.Data;
using ArticleHub.Models;
using ArticleHub.Services.Interfaces;
using ArticleHub.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ArticleHub.API.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _db;
        public CommentService(AppDbContext db) => _db = db;

        public async Task<ApiResponse<List<CommentDto>>> GetByArticleAsync(int articleId)
        {
            var comments = await _db.Comments
                .Include(c => c.Author)
                .Include(c => c.Replies).ThenInclude(r => r.Author)
                .Where(c => c.ArticleId == articleId && c.ParentId == null && !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return ApiResponse<List<CommentDto>>.Ok(comments.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<CommentDto>> CreateAsync(CreateCommentDto dto, int userId)
        {
            var comment = new Comment
            {
                Body = dto.Body.Trim(),
                ArticleId = dto.ArticleId,
                AuthorId = userId,
                ParentId = dto.ParentId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();

            await _db.Entry(comment).Reference(c => c.Author).LoadAsync();
            return ApiResponse<CommentDto>.Ok(MapToDto(comment));
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int commentId, int userId, string userRole)
        {
            var comment = await _db.Comments.FindAsync(commentId);
            if (comment is null) return ApiResponse<bool>.Fail("Comment not found.");

            if (comment.AuthorId != userId && userRole != "Admin")
                return ApiResponse<bool>.Fail("Unauthorized.");

            comment.IsDeleted = true;
            comment.Body = "[deleted]";
            await _db.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true, "Comment deleted.");
        }

        private static CommentDto MapToDto(Comment c) => new()
        {
            Id = c.Id,
            Body = c.Body,
            AuthorName = c.Author.FullName,
            CreatedAt = c.CreatedAt,
            ParentId = c.ParentId,
            Replies = c.Replies
                          .Where(r => !r.IsDeleted)
                          .OrderBy(r => r.CreatedAt)
                          .Select(MapToDto).ToList()
        };
    }
}
