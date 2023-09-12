using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DCP.DTO.Operator
{
    public class OperatorClaimForm
    {
        public string Id { get; set; }
        public string Start_point { get; set; }
        public string End_point { get; set; }
        public string Amount { get; set; }
        public string Amount_recipt { get; set; }
        public string Claim_status { get; set; }
        public string Ticket_Id { get; set; }
        public string Created_User_Id { get; set; }
        public string Updated_User_Id { get; set; }
    }

    public class OperatorClaimFormViewModel
    {
        public string Id { get; set; }
        public string Start_point { get; set; }
        public string End_point { get; set; }
        public string Amount { get; set; }
        public HttpPostedFileBase Amount_recipt { get; set; }
        public string Claim_status { get; set; }
        public string Ticket_Id { get; set; }
    }
}
