using ArticleHub.Services.Interfaces;
using ArticleHub.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArticleHub.API.Controllers
{
        [ApiController]
        [Route("api/articles")]
        public class ArticlesController : ControllerBase
        {
            private readonly IArticleService _articles;
            public ArticlesController(IArticleService articles) => _articles = articles;

            /// <summary>Get paged published articles with optional search/filter</summary>
            [HttpGet]
            public async Task<IActionResult> GetAll(
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] string? search = null,
                [FromQuery] int? categoryId = null,
                [FromQuery] string? tag = null)
            {
                var result = await _articles.GetAllAsync(page, pageSize, search, categoryId, tag);
                return Ok(result);
            }

            /// <summary>Get single article by slug</summary>
            [HttpGet("{slug}")]
            public async Task<IActionResult> GetBySlug(string slug)
            {
                var userId = GetUserId();
                var result = await _articles.GetBySlugAsync(slug, userId);
                return result.Success ? Ok(result) : NotFound(result);
            }

            /// <summary>Get trending articles (last 7 days)</summary>
            [HttpGet("trending")]
            public async Task<IActionResult> GetTrending([FromQuery] int count = 5)
            {
                var result = await _articles.GetTrendingAsync(count);
                return Ok(result);
            }

            /// <summary>Get articles by author</summary>
            [HttpGet("author/{authorId:int}")]
            public async Task<IActionResult> GetByAuthor(int authorId)
            {
                var result = await _articles.GetByAuthorAsync(authorId);
                return Ok(result);
            }

            /// <summary>Create new article — Author or Admin only</summary>
            [HttpPost]
            [Authorize(Roles = "Author,Admin")]
            public async Task<IActionResult> Create([FromBody] CreateArticleDto dto)
            {
                var userId = GetUserId();
                if (userId is null) return Unauthorized();

                var result = await _articles.CreateAsync(dto, userId.Value);
                return result.Success ? CreatedAtAction(nameof(GetBySlug),
                    new { slug = result.Data!.Slug }, result) : BadRequest(result);
            }

            /// <summary>Update existing article</summary>
            [HttpPut("{id:int}")]
            [Authorize(Roles = "Author,Admin")]
            public async Task<IActionResult> Update(int id, [FromBody] UpdateArticleDto dto)
            {
                dto.Id = id;
                var userId = GetUserId();
                if (userId is null) return Unauthorized();

                var result = await _articles.UpdateAsync(dto, userId.Value);
                return result.Success ? Ok(result) : BadRequest(result);
            }

            /// <summary>Delete article</summary>
            [HttpDelete("{id:int}")]
            [Authorize(Roles = "Author,Admin")]
            public async Task<IActionResult> Delete(int id)
            {
                var userId = GetUserId();
                var userRole = GetUserRole();
                if (userId is null) return Unauthorized();

                var result = await _articles.DeleteAsync(id, userId.Value, userRole!);
                return result.Success ? Ok(result) : BadRequest(result);
            }

            /// <summary>Like or unlike an article</summary>
            [HttpPost("{id:int}/like")]
            [Authorize]
            public async Task<IActionResult> ToggleLike(int id)
            {
                var userId = GetUserId();
                if (userId is null) return Unauthorized();

                var result = await _articles.ToggleLikeAsync(id, userId.Value);
                return Ok(result);
            }

            /// <summary>Bookmark or remove bookmark</summary>
            [HttpPost("{id:int}/bookmark")]
            [Authorize]
            public async Task<IActionResult> ToggleBookmark(int id)
            {
                var userId = GetUserId();
                if (userId is null) return Unauthorized();

                var result = await _articles.ToggleBookmarkAsync(id, userId.Value);
                return Ok(result);
            }

            // ── Helpers ──────────────────────────────────────────────────────────────
            private int? GetUserId() => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
            private string? GetUserRole() => User.FindFirstValue(ClaimTypes.Role);
        }
    
}
