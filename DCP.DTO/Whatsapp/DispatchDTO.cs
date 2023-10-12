using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Whatsapp
{
    public class DispatchDTO
    {
        public string TicketId { get; set; }
        public string Staff_Name { get; set; }
        public string Ticket_Work_Date { get; set; }
        public string Customer_Company { get; set; }
        public string Site_Name { get; set; }
        public string Site_Location { get; set; }
        public string Site_Contact_Person_Phone { get; set; }
        public string Ticket_Start_Time { get; set; }
        public string Pump_Machine_Number { get; set; }
        public string Number_Of_Parttime { get; set; }
        public string Parttime_List { get; set; }
        public string OperatorContactNo { get; set; }
        public string PipeFixerContactNo { get; set; }
    }

}
