using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Contract
{
    public class ContractPdfModel
    {
        public ContractBasicInfo BasicInfo { get; set; }
        public List<ContractQuotationItems> Items { get; set; }
        public string ContractTermsAndConditions { get; set; }
    }
        
    public class ContractBasicInfo
    {
        public string Id { get; set; }
        public string Customer { get; set; }
        public string Contract_Number { get; set; }
        public string Contact_Person_Name { get; set; }
        public string Contact_Person_Phone { get; set; }
        public string Contact_Person_Email { get; set; }
        public string Contact_Person_Fax { get; set; }
        public string Contract_Start_Date { get; set; }
        public string Contract_End_Date { get; set; }
        public string Start_Time { get; set; }
        public string End_Time { get; set; }
        public string Operation_Start_Time { get; set; }
        public string Operation_End_Time { get; set; }
        public string Trailer_In_Time { get; set; }
        public string Trailer_Out_Time { get; set; }
        public string Payment_Term { get; set; }
        public string Sales_Person { get; set; }
        public string Sales_Phone { get; set; }
        public string Site_Name { get; set; }
        public string Site_Location { get; set; }

    }

    public class ContractQuotationItems
    {
        public string Id { get; set; }
        public string Work_item_Group { get; set; }
        public string Item_Number { get; set; }
        public string Item_Description { get; set; }
        public string Pump_Machine { get; set; }
        public string Item_Type { get; set; }
        public string Discount { get; set; }
        public string Item_Day_Rate { get; set; }
        public string Item_Month_Rate { get; set; }
        public string Template { get; set; }
        public int sequence { get; set; }
    }
}
