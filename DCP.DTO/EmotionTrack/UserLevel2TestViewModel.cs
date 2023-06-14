using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.EmotionTrack
{
    public class UserLevel2TestRequestViewModel
    {
        [Required]
        public DateTime TRACK_DATE { get; set; }
        [Required]
        public int TEST_ID { get; set; }
        public List<UserLevel2Test> SUBMIT_TEST_LIST { get; set; }
    }
    public class UserLevel2Test
    {
        public int DETQ_ID { get; set; }
        public int DETQ_ANS_ID { get; set; }
        public int DETQ_ANS_MARKS { get; set; }
        //public bool IS_SKIPPED { get; set; }
    }
}
