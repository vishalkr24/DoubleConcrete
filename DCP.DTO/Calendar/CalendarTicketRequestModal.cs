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
}
