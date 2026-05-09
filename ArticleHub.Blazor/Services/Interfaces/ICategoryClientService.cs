using ArticleHub.Shared.DTOs;

namespace ArticleHub.Blazor.Services.Interfaces
{
    public interface ICategoryClientService
    {
        Task<ApiResponse<List<CategoryDto>>?> GetAllAsync();
    }
}
