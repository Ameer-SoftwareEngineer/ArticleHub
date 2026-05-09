using System;
using System.Collections.Generic;
using System.Text;

namespace ArticleHub.Shared.DTOs
{
    public class UpdateArticleDto : CreateArticleDto
    {
        public int Id { get; set; }
    }
}
