using ArticleHub.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArticleHub.Shared.DTOs
{
    public class CreateArticleDto
    {
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string? FeaturedImage { get; set; }
        public int CategoryId { get; set; }
        public List<string> Tags { get; set; } = new();
        public ArticleStatus Status { get; set; } = ArticleStatus.Draft;
        public string? MetaTitle { get; set; }
        public string? MetaDesc { get; set; }
        public DateTime? ScheduledAt { get; set; }
    }
}
