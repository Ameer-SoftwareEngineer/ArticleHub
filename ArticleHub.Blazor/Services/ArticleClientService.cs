using ArticleHub.Blazor.Services.Interfaces;
using ArticleHub.Shared.DTOs;

namespace ArticleHub.Blazor.Services
{
    public class ArticleClientService : IArticleClientService
    {
        private readonly HttpClient _http;
        public ArticleClientService(HttpClient http) => _http = http;

        public async Task<ApiResponse<PagedResult<ArticleListDto>>?> GetAllAsync(
            int page = 1, int pageSize = 10, string? search = null, int? categoryId = null, string? tag = null)
        {
            var url = $"api/articles?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(search)) url += $"&search={Uri.EscapeDataString(search)}";
            if (categoryId.HasValue) url += $"&categoryId={categoryId}";
            if (!string.IsNullOrWhiteSpace(tag)) url += $"&tag={Uri.EscapeDataString(tag)}";
            return await _http.GetFromJsonAsync<ApiResponse<PagedResult<ArticleListDto>>>(url);
        }

        public Task<ApiResponse<ArticleDetailDto>?> GetBySlugAsync(string slug)
            => _http.GetFromJsonAsync<ApiResponse<ArticleDetailDto>>($"api/articles/{slug}");

        public Task<ApiResponse<List<ArticleListDto>>?> GetTrendingAsync(int count = 5)
            => _http.GetFromJsonAsync<ApiResponse<List<ArticleListDto>>>($"api/articles/trending?count={count}");

        public async Task<ApiResponse<ArticleDetailDto>?> CreateAsync(CreateArticleDto dto)
        {
            var res = await _http.PostAsJsonAsync("api/articles", dto);
            return await res.Content.ReadFromJsonAsync<ApiResponse<ArticleDetailDto>>();
        }

        public async Task<ApiResponse<ArticleDetailDto>?> UpdateAsync(int id, UpdateArticleDto dto)
        {
            var res = await _http.PutAsJsonAsync($"api/articles/{id}", dto);
            return await res.Content.ReadFromJsonAsync<ApiResponse<ArticleDetailDto>>();
        }

        public async Task<ApiResponse<bool>?> DeleteAsync(int id)
        {
            var res = await _http.DeleteAsync($"api/articles/{id}");
            return await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }

        public async Task<ApiResponse<bool>?> ToggleLikeAsync(int id)
        {
            var res = await _http.PostAsync($"api/articles/{id}/like", null);
            return await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }

        public async Task<ApiResponse<bool>?> ToggleBookmarkAsync(int id)
        {
            var res = await _http.PostAsync($"api/articles/{id}/bookmark", null);
            return await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
    }
}
