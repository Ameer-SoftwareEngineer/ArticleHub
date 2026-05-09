using ArticleHub.Blazor.Services.Interfaces;
using ArticleHub.Shared.DTOs;
using Microsoft.AspNetCore.Components.Authorization;

namespace ArticleHub.Blazor.Services
{
    public class AuthClientService : IAuthClientService
    {
        private readonly HttpClient _http;
        private readonly JwtAuthStateProvider _auth;

        public AuthClientService(HttpClient http, AuthenticationStateProvider auth)
        {
            _http = http;
            _auth = (JwtAuthStateProvider)auth;
        }

        public async Task<ApiResponse<AuthResponseDto>?> RegisterAsync(RegisterDto dto)
        {
            var res = await _http.PostAsJsonAsync("api/auth/register", dto);
            var data = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            if (data?.Success == true) await _auth.NotifyLoginAsync(data.Data!.Token);
            return data;
        }

        public async Task<ApiResponse<AuthResponseDto>?> LoginAsync(LoginDto dto)
        {
            var res = await _http.PostAsJsonAsync("api/auth/login", dto);
            var data = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
            if (data?.Success == true) await _auth.NotifyLoginAsync(data.Data!.Token);
            return data;
        }
    }
}
