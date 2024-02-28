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

    public class OperatorEndorsePipeDetails
    {
        public int Client_Endorse_Id { get; set; }
        public string Item_name { get; set; }
        public float Fixed_Pipe_Quantity { get; set; }
        public float Loose_Pipe_Quantity { get; set; }
        public int Pipe_Detail_Id { get; set; }
    }

    public class OperatorEndorseViewModel
    {
        public string StoneQuantity { get; set; }
        public string OperationStart { get; set; }
        public string OperationEnd { get; set; }
        public string PartTimeStart { get; set; }
        public string PartTimeEnd { get; set; }
        public List<OperatorEndorsePipeDetails> pipeDetails { get; set; }
        public OperatorEndorse endorse { get; set; }
    }


}
