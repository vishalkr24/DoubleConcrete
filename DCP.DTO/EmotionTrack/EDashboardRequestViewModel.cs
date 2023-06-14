using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.EmotionTrack
{
    public class EDashboardRequestViewModel
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime TRACK_DATE { get; set; } = DateTime.Now;
    }
}
