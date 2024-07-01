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
        public List<IdTemplateModel> Ids { get; set; }
        public int ContractId { get; set; }
    }

    public class IdTemplateModel
    {
        public string Id { get; set; }
        public string Template { get; set; } = "-1";
    }


    public class AddItemMasterTotemplateModel
    {
        public string RequestData { get; set; }
        public int TemplateId { get; set; }

    }

    public class AddPipeDetailsModel
    {
        public string RequestData { get; set; }
        public int Order_Details_Id { get; set; }
        public string formGroupKey { get; set; }
    }

    public class PipeDetailsViewModel
    {
        public string Id { get; set; }
        public string Item_number { get; set; }
        public string Quantity { get; set; }
        public string From_Pipe_Details { get; set; }
    }



}
