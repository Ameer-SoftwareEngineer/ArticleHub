using ArticleHub.Blazor.Services.Interfaces;
using ArticleHub.Shared.DTOs;

namespace ArticleHub.Blazor.Services
{
    public class CategoryClientService : ICategoryClientService
    {
        private readonly HttpClient _http;
        public CategoryClientService(HttpClient http) => _http = http;

        public Task<ApiResponse<List<CategoryDto>>?> GetAllAsync()
            => _http.GetFromJsonAsync<ApiResponse<List<CategoryDto>>>("api/categories");
    }
}
