using ArticleHub.Data;
using ArticleHub.Models;
using ArticleHub.Services.Interfaces;
using ArticleHub.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ArticleHub.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _db;
        public CategoryService(AppDbContext db) => _db = db;

        public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync()
        {
            var cats = await _db.Categories
                .Include(c => c.Articles)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    ArticleCount = c.Articles.Count
                })
                .ToListAsync();

            return ApiResponse<List<CategoryDto>>.Ok(cats);
        }

        public async Task<ApiResponse<CategoryDto>> CreateAsync(string name, string slug)
        {
            if (await _db.Categories.AnyAsync(c => c.Slug == slug))
                return ApiResponse<CategoryDto>.Fail("Category slug already exists.");

            var cat = new Category { Name = name.Trim(), Slug = slug.ToLower().Trim() };
            _db.Categories.Add(cat);
            await _db.SaveChangesAsync();

            return ApiResponse<CategoryDto>.Ok(new CategoryDto
            {
                Id = cat.Id,
                Name = cat.Name,
                Slug = cat.Slug,
                ArticleCount = 0
            });
        }
    }
}