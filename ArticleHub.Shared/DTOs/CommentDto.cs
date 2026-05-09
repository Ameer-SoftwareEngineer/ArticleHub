using System;
using System.Collections.Generic;
using System.Text;

namespace ArticleHub.Shared.DTOs
{
    public class CommentDto
    {
        public int Id { get; set; }
        public string Body { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int? ParentId { get; set; }
        public List<CommentDto> Replies { get; set; } = new();
    }
}
