using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.ZoomModel
{
    public class CreateZoomUserMeetingViewModel
    {
        public string UserId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Duration { get; set; }
        public string Topic { get; set; }
        public string Agenda { get; set; }
        public bool AudioEnable { get; set; }
        public bool VideoEnable { get; set; }

    }
}
