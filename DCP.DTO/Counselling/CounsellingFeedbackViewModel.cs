using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Counselling
{
    public class MoodiesFeedbackViewModel
    {
        [Required]
        public string M_USER_FEEDBACK { get; set; }
        [Required]
        public float RATTING_POINT { get; set; }
    }
    public class CounsellorFeedbackViewModel
    {
        public string CLLR_FEEDBCAK { get; set; }
        public string CLLR_NOTES { get; set; }
    }
}
