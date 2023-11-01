using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Contract
{
    public class ContractItemTemplModel
    {
        public int TemplateId { get; set; }
        public int ContractId { get; set; }
    }

    public class ContractItemsMasterModel
    {
        public string Ids { get; set; }
        public int ContractId { get; set; }
    }


    public class AddItemMasterTotemplateModel {
        public string RequestData { get; set; }
        public int TemplateId { get; set; }
        
    }

    public class AddPipeDetailsModel
    {
        public string RequestData { get; set; }
        public int Order_Details_Id { get; set; }
        public string formGroupKey { get; set; }
    }



}
