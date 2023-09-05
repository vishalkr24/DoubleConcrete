using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Invoice
{
    public class InvoiceMaster
    {
        public string Item { get; set; }
        public string Ticket { get; set; }
        public string Status { get; set; } = "Manual";
    }
}
