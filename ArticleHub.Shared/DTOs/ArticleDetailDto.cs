using System;
using System.Collections.Generic;
using System.Text;

namespace ArticleHub.Shared.DTOs
{
    public class ArticleDetailDto : ArticleListDto
    {
        public string Body { get; set; } = string.Empty;
        public string MetaTitle { get; set; } = string.Empty;
        public string MetaDesc { get; set; } = string.Empty;
        public bool IsLikedByUser { get; set; }
        public bool IsBookmarked { get; set; }
    }
}
