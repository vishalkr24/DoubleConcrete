using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Invoice
{
    public class InvoiceMaster
    {
        public string Id { get; set; }
        public string Item { get; set; }
        public string Ticket { get; set; }
        public string Status { get; set; } = "Manual";
        public string Invoice_Item_Quantity { get; set; }
        public string Invoice_Item_Price { get; set; }
        public string Invoice_Item_Type { get; set; } = "Quotation";
        public string Quotation_Item_Id { get; set; }
        public string Invoice_Item_Description { get; set; }
        public string Invoice_Item_Rate_By { get; set; }
    }
}
