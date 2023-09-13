using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.DeliveryDriver
{
    public class OperatorItems
    {
        public int TicketId { get; set; }
        public Itemms[] Itemms { get; set; }
    }
    public class OperatorItemsUpdate
    {
        public int TicketId { get; set; }
        public int LogId { get; set; }
        public Itemms[] Itemms { get; set; }
    }


    public class Itemms
    {


        public int ItemId { get; set; }
        public int Quantity { get; set; }

    }

    public class ReturnItems
    {
        public int TicketId { get; set; }
        public ReturnItemms[] Itemms { get; set; }
    }

    public class ReturnItemsUpdate
    {
        public int TicketId { get; set; }
        public int LogId { get; set; }
        public ReturnItemms[] Itemms { get; set; }
    }

    public class ReturnItemms
    {

        public int ItemId { get; set; }
        public int Quantity { get; set; }
    }


    public class ClientEndorseData
    {

        public int id { get; set; }
        public int LogId { get; set; }
    }



    public class DeliveryReturnEndorse
    {

        public int LogId { get; set; }

        public string Client_endorse_remark { get; set; }

        public string Password { get; set; }


        public string Signature { get; set; }
        public int TicketId { get; set; }
    }







    public class DeliveryStatus
    {
        public string Transection_type { get; set; }
        public string Transection_date { get; set; }
        public string Status { get; set; }  
    }

}
