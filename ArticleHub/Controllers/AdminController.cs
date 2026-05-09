using ArticleHub.Data;
using ArticleHub.Shared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArticleHub.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    /// <summary>Site-wide analytics summary</summary>
    [HttpGet("analytics")]
    public async Task<IActionResult> GetAnalytics()
    {
        var now = DateTime.UtcNow;
        var result = new
        {
            TotalArticles = await _db.Articles.CountAsync(),
            PublishedArticles = await _db.Articles.CountAsync(a => a.Status == ArticleStatus.Published),
            TotalUsers = await _db.Users.CountAsync(),
            TotalComments = await _db.Comments.CountAsync(c => !c.IsDeleted),
            TotalViews = await _db.Articles.SumAsync(a => (long)a.ViewCount),
            NewUsersThisMonth = await _db.Users.CountAsync(u =>
                u.CreatedAt.Month == now.Month && u.CreatedAt.Year == now.Year),
            TopArticles = await _db.Articles
                .Include(a => a.Author)
                .Where(a => a.Status == ArticleStatus.Published)
                .OrderByDescending(a => a.ViewCount)
                .Take(5)
                .Select(a => new { a.Id, a.Title, a.Slug, a.ViewCount, Author = a.Author.FullName })
                .ToListAsync()
        };
        return Ok(result);
    }

    /// <summary>List all users</summary>
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var users = await _db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString(),
                u.IsActive,
                u.CreatedAt,
                ArticleCount = _db.Articles.Count(a => a.AuthorId == u.Id)
            })
            .ToListAsync();

        return Ok(users);
    }

    /// <summary>Change user role</summary>
    [HttpPatch("users/{id:int}/role")]
    public async Task<IActionResult> ChangeRole(int id, [FromBody] string role)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        if (!Enum.TryParse<UserRole>(role, true, out var parsed))
            return BadRequest("Invalid role.");

        user.Role = parsed;
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Role updated to {role}" });
    }

    /// <summary>Ban or activate a user</summary>
    [HttpPatch("users/{id:int}/status")]
    public async Task<IActionResult> ToggleUserStatus(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
        return Ok(new { message = user.IsActive ? "User activated." : "User banned." });
    }

    /// <summary>All articles (any status) for admin moderation</summary>
    [HttpGet("articles")]
    public async Task<IActionResult> GetAllArticles([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var total = await _db.Articles.CountAsync();
        var items = await _db.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new
            {
                a.Id,
                a.Title,
                a.Slug,
                Status = a.Status.ToString(),
                Author = a.Author.FullName,
                Category = a.Category.Name,
                a.ViewCount,
                a.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, items });
    }
}