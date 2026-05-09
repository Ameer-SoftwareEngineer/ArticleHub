using ArticleHub.Services.Interfaces;
using ArticleHub.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArticleHub.API.Controllers;

// ════════════════════════════════════════════════════════════
//  CATEGORIES
// ════════════════════════════════════════════════════════════
[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _cats;
    public CategoriesController(ICategoryService cats) => _cats = cats;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _cats.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CategoryDto dto)
    {
        var result = await _cats.CreateAsync(dto.Name, dto.Slug);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

// ════════════════════════════════════════════════════════════
//  COMMENTS
// ════════════════════════════════════════════════════════════
[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _comments;
    public CommentsController(ICommentService comments) => _comments = comments;

    [HttpGet("{articleId:int}")]
    public async Task<IActionResult> GetByArticle(int articleId)
        => Ok(await _comments.GetByArticleAsync(articleId));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateCommentDto dto)
    {
        var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        if (userId == 0) return Unauthorized();
        var result = await _comments.CreateAsync(dto, userId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
        var userRole = User.FindFirstValue(ClaimTypes.Role) ?? "";
        if (userId == 0) return Unauthorized();
        var result = await _comments.DeleteAsync(id, userId, userRole);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}