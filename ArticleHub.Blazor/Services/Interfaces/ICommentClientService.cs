using ArticleHub.Shared.DTOs;

namespace ArticleHub.Blazor.Services.Interfaces
{
    public interface ICommentClientService
    {
        Task<ApiResponse<List<CommentDto>>?> GetByArticleAsync(int articleId);
        Task<ApiResponse<CommentDto>?> CreateAsync(CreateCommentDto dto);
        Task<ApiResponse<bool>?> DeleteAsync(int id);
    }
}
