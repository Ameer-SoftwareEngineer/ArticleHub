using ArticleHub.Shared.DTOs;

namespace ArticleHub.Blazor.Services.Interfaces
{
    public interface IArticleClientService
    {
        Task<ApiResponse<PagedResult<ArticleListDto>>?> GetAllAsync(int page = 1, int pageSize = 10, string? search = null, int? categoryId = null, string? tag = null);
        Task<ApiResponse<ArticleDetailDto>?> GetBySlugAsync(string slug);
        Task<ApiResponse<List<ArticleListDto>>?> GetTrendingAsync(int count = 5);
        Task<ApiResponse<ArticleDetailDto>?> CreateAsync(CreateArticleDto dto);
        Task<ApiResponse<ArticleDetailDto>?> UpdateAsync(int id, UpdateArticleDto dto);
        Task<ApiResponse<bool>?> DeleteAsync(int id);
        Task<ApiResponse<bool>?> ToggleLikeAsync(int id);
        Task<ApiResponse<bool>?> ToggleBookmarkAsync(int id);
    }
}
