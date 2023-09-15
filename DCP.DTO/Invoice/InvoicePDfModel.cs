using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Invoice
{
    public class InvoicePDfModel
    {
        public string Id { get; set; }
        public string Invoice_Number { get; set; }
        public string Customer_Id { get; set; }
        public string Created_By_User_Id { get; set; }
        public string Pdf_Path { get; set; }
    }

    public class InvoicePDFViewModel
    {
        public InvoicePDfModel invoice { get; set; }
        public List<InvoicePDFItemModel> items { get; set; }
    }

    public class InvoicePDFItemModel
    {
        public string Invoice_Item_Id { get; set; }
        public string Original_Item_Id { get; set; }
        public string Pdf_Id { get; set; }
        public string Contract_Id { get; set; }
        public float Quantity { get; set; }
    }
}
