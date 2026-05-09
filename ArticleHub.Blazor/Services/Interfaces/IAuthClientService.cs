using ArticleHub.Shared.DTOs;

namespace ArticleHub.Blazor.Services.Interfaces
{
    public interface IAuthClientService
    {
        Task<ApiResponse<AuthResponseDto>?> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<AuthResponseDto>?> LoginAsync(LoginDto dto);
    }
}
