using ArticleHub.Services.Interfaces;
using ArticleHub.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ArticleHub.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
            private readonly IAuthService _auth;
            public AuthController(IAuthService auth) => _auth = auth;

            /// <summary>Register a new user</summary>
            [HttpPost("register")]
            public async Task<IActionResult> Register([FromBody] RegisterDto dto)
            {
                var result = await _auth.RegisterAsync(dto);
                return result.Success ? Ok(result) : BadRequest(result);
            }

            /// <summary>Login and receive JWT token</summary>
            [HttpPost("login")]
            public async Task<IActionResult> Login([FromBody] LoginDto dto)
            {
                var result = await _auth.LoginAsync(dto);
                return result.Success ? Ok(result) : Unauthorized(result);
            }
        
    }
}
