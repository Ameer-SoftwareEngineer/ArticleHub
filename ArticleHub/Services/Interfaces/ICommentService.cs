using ArticleHub.Shared.DTOs;

namespace ArticleHub.Services.Interfaces
{
    public interface ICommentService
    {
        Task<ApiResponse<List<CommentDto>>> GetByArticleAsync(int articleId);
        Task<ApiResponse<CommentDto>> CreateAsync(CreateCommentDto dto, int userId);
        Task<ApiResponse<bool>> DeleteAsync(int commentId, int userId, string userRole);
    }
}
