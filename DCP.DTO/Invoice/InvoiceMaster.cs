using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Invoice
{
    public class InvoiceMaster
    {
        

        public int Id { get; set; }
        public string Part_time_remarks { get; set; }
        public string Stone_quantity { get; set; }
        public int Ticket_Id { get; set; }
        public string Part_time_start { get; set; }
        public string Part_time_end { get; set; }
        public string Created_User_Id { get; set; }
    }
}
