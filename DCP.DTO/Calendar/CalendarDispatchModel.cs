using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Calendar
{
    public class CalendarDipatchModal
    {
        public string Ticket_Id { get; set; }
        public string Dispatch_Type { get; set; }
        public string Type_Id { get; set; }
        public string Previous_Id { get; set; }
        public string Dispatch_Status { get; set; }
        public string Display_Name { get; set; }
        public string Remove_After_Drag { get; set; }
        public string Dispatch_Date { get; set; }

    }

}
