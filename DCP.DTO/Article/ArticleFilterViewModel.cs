using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Article
{
    public class ArticleFilterViewModel: FilterViewModel
    {
        public int catid { get; set; }
    }
    public class SortDTOViewModel
    {
        public string field { get; set; }
        public string dir { get; set; }
    }
    public class ArticleAdminComment
    {
        [Required]
        public int id { get; set; }
        [Required]
        public string comment { get; set; }
    }
}
