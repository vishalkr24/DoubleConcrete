using DCP.DTO.Operator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Invoice
{
    public class InvoicePDfDetailsModel
    {
        public string Id { get; set; }
        public string Invoice_Number { get; set; }
        public string Customer_Id { get; set; }
        public string Contract_Id { get; set; }
        public string Created_By_User_Id { get; set; }
        public string Pdf_Path { get; set; }
        public float Grand_Total { get; set; }
    }

    public class InvoicePDfHeaderDetailsModel
    {
        public string Customer_Name { get; set; }
        public string Customer_Number { get; set; }
        public string Contact_Person_Name { get; set; }
        public string Contact_Person_Phone { get; set; }
        public string Contact_Person_Fax { get; set; }
        public string Site_Name { get; set; }
        public string Site_Location { get; set; }
        public string Sales_Person { get; set; }
        public string Payment_Terms { get; set; } = "";
        public string Order_Number { get; set; }
        public string Contract_Number { get; set; }
        public string Invoice_Number { get; set; }
        public string PDF_Date { get; set; }
        public float Grand_Total { get; set; }
    }

    public class InvoicePDFFGModel
    {
        public InvoicePDfDetailsModel invoice { get; set; }
        public List<InvoicePDFItemModel> items { get; set; }
    }

    public class InvoicePDFItemModel
    {
        public string Invoice_Item_Id { get; set; } // Id of Item from invoice master
        public string Original_Item_Id { get; set; } // Id of item from pipe details or quotation
        public string Pdf_Id { get; set; } // Master Pdf Id
        public string Contract_Id { get; set; }
        public string Item_Number { get; set; }
        public string Item_Description { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public float Discount { get; set; }
        public float Total { get; set; }
        public string Ticket_Date { get; set; }
    }

    public class InvoicePDF
    {
        public InvoicePDfHeaderDetailsModel invoice { get; set; }
        public List<InvoicePDFItemModel> items { get; set; }
    }

    public class InvoiceClientEndorseModel
    {
        public string Id { get; set; }
        public string Stone_Quantity { get; set; }
        public string Number_Of_Part_Time { get; set; }
        public string Pump_category { get; set; }
        public string Pump_category_contract { get; set; }
        public string Client_Remarks { get; set; }
        public string Client_Signature { get; set; }
        public string Pipe_Fixers { get; set; }
        public string Pump_Number { get; set; }
        public string Pump_Type { get; set; }
        public string Part_Time_Start { get; set; }
        public string Part_Time_End { get; set; }
        public string Operation_Start_Time { get; set; }
        public string Operation_End_Time { get; set; }
        public string Operator_Name { get; set; }
        public string Ticket_No { get; set; }
        public string Endorsed_By { get; set; }
        public string Endorse_Type { get; set; }
        public List<OperatorEndorsePipeDetails> PipeDetails { get; set; }
    }

}
