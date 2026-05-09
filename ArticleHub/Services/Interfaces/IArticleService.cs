using ArticleHub.Shared.DTOs; 

namespace ArticleHub.Services.Interfaces
{
    public interface IArticleService
    {
        Task<ApiResponse<Shared.DTOs.PagedResult<ArticleListDto>>> GetAllAsync(int page, int pageSize, string? search, int? categoryId, string? tag); Task<ApiResponse<ArticleDetailDto>> GetBySlugAsync(string slug, int? userId);
        Task<ApiResponse<ArticleDetailDto>> CreateAsync(CreateArticleDto dto, int authorId);
        Task<ApiResponse<ArticleDetailDto>> UpdateAsync(UpdateArticleDto dto, int userId);
        Task<ApiResponse<bool>> DeleteAsync(int id, int userId, string userRole);
        Task<ApiResponse<bool>> ToggleLikeAsync(int articleId, int userId);
        Task<ApiResponse<bool>> ToggleBookmarkAsync(int articleId, int userId);
        Task<ApiResponse<List<ArticleListDto>>> GetTrendingAsync(int count = 5);
        Task<ApiResponse<List<ArticleListDto>>> GetByAuthorAsync(int authorId);
    }
}
