using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Operator
{


    public class OperatorEndorse
    {


        public string Client_endorse_remark { get; set; }

        public string Password { get; set; }


        public string Signature { get; set; }
        public int TicketId { get; set; }
    }

    public class OperatorEndorseViewModel
    {
        public string StoneQuantity { get; set; }
        public string OperationStart { get; set; }
        public string OperationEnd { get; set; }
        public string PartTimeStart { get; set; }
        public string PartTimeEnd { get; set; }
        public OperatorEndorse endorse { get; set; }
    }


}
