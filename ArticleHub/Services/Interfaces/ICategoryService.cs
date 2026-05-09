using ArticleHub.Shared.DTOs;

namespace ArticleHub.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse<List<CategoryDto>>> GetAllAsync();
        Task<ApiResponse<CategoryDto>> CreateAsync(string name, string slug);
    }
}
