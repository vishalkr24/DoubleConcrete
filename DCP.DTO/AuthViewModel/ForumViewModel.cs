using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.AuthViewModel
{
    public class ForumViewModel
    {
        [Required]
        public string FRM_CAT_ID { get; set; }
        [Required]
        public string FRM_TITLE { get; set; }
        public string FRM_BANNER { get; set; }
        public string FRM_CONTENT { get; set; }
        public string FRM_LINKS { get; set; }
        [Required]
        public string FRM_USER_ID { get; set; }
        public string FRM_FILES { get; set; }
        public string IS_RECOMMENDED { get; set; } = "NO";
    }

    public class UpdateForumViewModel
    {
        [Required]
        public string FRM_CAT_ID { get; set; }
        [Required]
        public string FRM_TITLE { get; set; }
        public string FRM_BANNER { get; set; }
        public string FRM_CONTENT { get; set; }
        public string FRM_LINKS { get; set; }
        [Required]
        public string FRM_USER_ID { get; set; }
        public string FRM_FILES { get; set; }
        public string IS_RECOMMENDED { get; set; } = "NO";
    }

    public class ViewsForumModel
    {
        [Required]
        public string FRM_ID { get; set; }
    }
    public class ForumLikesModel
    {
        [Required]
        public string FRM_ID { get; set; }
    }

    public class ForumReportModel
    {
        [Required]
        public string FRM_ID { get; set; }
    }

    public class ForumCommentsModel
    {
        [Required]
        public string FRM_ID { get; set; }
        [Required]
        public string FRM_COMMENT { get; set; }
    }

    public class ForumCommentsLikeModel
    {
        [Required]
        public string FRMC_ID { get; set; }
    }
    public class ForumCommentsReportModel
    {
        [Required]
        public string FRMC_ID { get; set; }
    }
}
