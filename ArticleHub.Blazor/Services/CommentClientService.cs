using ArticleHub.Blazor.Services.Interfaces;
using ArticleHub.Shared.DTOs;

namespace ArticleHub.Blazor.Services
{
    public class CommentClientService : ICommentClientService
    {
        private readonly HttpClient _http;
        public CommentClientService(HttpClient http) => _http = http;

        public Task<ApiResponse<List<CommentDto>>?> GetByArticleAsync(int articleId)
            => _http.GetFromJsonAsync<ApiResponse<List<CommentDto>>>($"api/comments/{articleId}");

        public async Task<ApiResponse<CommentDto>?> CreateAsync(CreateCommentDto dto)
        {
            var res = await _http.PostAsJsonAsync("api/comments", dto);
            return await res.Content.ReadFromJsonAsync<ApiResponse<CommentDto>>();
        }

        public async Task<ApiResponse<bool>?> DeleteAsync(int id)
        {
            var res = await _http.DeleteAsync($"api/comments/{id}");
            return await res.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        }
    }
}
