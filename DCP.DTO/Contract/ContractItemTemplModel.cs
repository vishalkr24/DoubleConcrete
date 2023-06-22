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
    public class AddItemMasterTotemplateModel {
        public string RequestData { get; set; }
        public int TemplateId { get; set; }
    }
}
