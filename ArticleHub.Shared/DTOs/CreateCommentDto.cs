using System;
using System.Collections.Generic;
using System.Text;

namespace ArticleHub.Shared.DTOs
{
    public class CreateCommentDto
    {
        public string Body { get; set; } = string.Empty;
        public int ArticleId { get; set; }
        public int? ParentId { get; set; }
    }
}
