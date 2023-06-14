using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.EmotionTrack
{
    public class MoodiesUserEventViewModel
    {
        public int Id { get; set; }
        public string formGroupKey { get; set; }
        public string USER_ID { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
        public DateTime? start { get; set; }
        public string EMOOD_ID { get; set; }
        public string EMOOD_COLOR { get; set; }
        public string EVENT_TYPE { get; set; }
    }

    public class EventFilter
    {
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime startTime { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime endTime { get; set; }
    }
    public class BookingSlotEventFilter
    {
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FromDate { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime ToDate { get; set; }
    }
}
