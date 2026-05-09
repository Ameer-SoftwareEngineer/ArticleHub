using System;
using System.Collections.Generic;
using System.Text;

namespace ArticleHub.Shared.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int ArticleCount { get; set; }
    }

}
