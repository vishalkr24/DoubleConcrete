using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.EmotionTrack
{
    public class UserDailyEmotionTrackerViewModel
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime TRACK_DATE { get; set; }
        public int EMOOD_ID { get; set; }
        public string EDAIRY { get; set; }
        public List<EmotionIssues> EmotionIssues { get; set; }
        public List<EmotionBelowMood> EmotionBelowMoods { get; set; }
        public List<EmotionPhysicalCondition> EmotionPhysicalConditions { get; set; }
    }
    public class EmotionIssues
    {
        public int EISSUE_ID { get; set; }
    }
    public class EmotionBelowMood
    {
        public int EBMOOD_ID { get; set; }
        public int EBMOOD_MARK { get; set; }
    }
    public class EmotionPhysicalCondition
    {
        public int EPHYS_COND_ID { get; set; }
    }
}
