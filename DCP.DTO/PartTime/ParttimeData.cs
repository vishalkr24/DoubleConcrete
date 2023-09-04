using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.PartTime
{
    public class ParttimeData
    {
        public int Id { get; set; }        
        public string Part_time_remarks { get; set; }
        public int TicketId { get; set; }
        public string Part_time_start { get; set; }
        public string Part_time_end { get; set; }
    }
}
