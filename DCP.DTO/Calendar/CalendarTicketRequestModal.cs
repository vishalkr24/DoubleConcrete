using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Calendar
{
    public class CalendarTicketRequestModal
    {
        [Required]
        public string startDate { get; set; }
    }

    public class CalendarPerMachineRequestModal
    {
        [Required]
        public string startDate { get; set; }
        [Required]
        public string endDate { get; set; }

    }
    public class StaffCalendarData {

        public string userId { get; set; }
        public int EventId { get; set; }
    }

    public class CalendarDispatch
    {
        public string type { get; set; }
        public string id { get; set; }
        public string ticket { get; set; }
    }
    public class CalendarDispatchAll
    {
        public string type { get; set; }
        public string startDate { get; set; }
        public string id { get; set; }
        public string ticket { get; set; }
    }
}
