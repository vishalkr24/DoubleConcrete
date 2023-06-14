using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.AuthViewModel
{
    public class ArticleViewModel
    {
        public string AR_IMAGES { get; set; }
        [Required]
        public string AR_CAT_ID { get; set; }
        [Required]
        public string AR_TITLE { get; set; }
        public string AR_YOUTUBE_LINKS { get; set; }
        public string AR_CONTENT { get; set; }
        public string IS_ADMIN_APPROVED { get; set; }
        public string AR_APPROVED_DATE { get; set; }
        [Required]
        public string CLLR_ID { get; set; }
        public string IS_RECOMMENDED { get; set; } = "NO";
    }

    public class UpdateArticleViewModel
    {
        public string AR_IMAGES { get; set; }
        [Required]
        public string AR_CAT_ID { get; set; }
        [Required]
        public string AR_TITLE { get; set; }
        public string AR_YOUTUBE_LINKS { get; set; }
        public string AR_CONTENT { get; set; }
        public string IS_ADMIN_APPROVED { get; set; }
        public string AR_APPROVED_DATE { get; set; }
        [Required]
        public string CLLR_ID { get; set; }
        public string IS_RECOMMENDED { get; set; } = "NO";
    }


}
