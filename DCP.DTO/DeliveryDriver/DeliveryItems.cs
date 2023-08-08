using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.DeliveryDriver
{
    public class DeliveryItems
    {
        public int TicketId { get; set; }
        public Itemms[] Itemms { get; set; }
    }


    public class Itemms
    {

        public int ItemsDeliveryId { get; set; }
        public int ItemId { get; set; }
        public int OrderItem_Id { get; set; }
        public int DeliveryQuantity { get; set; }
    }

    public class ReturnItems
    {
        public int TicketId { get; set; }
        public ReturnItemms[] Itemms { get; set; }
    }

    public class ReturnItemms
    {

        public int ItemsDeliveryId { get; set; }
        public int ItemId { get; set; }
        public int OrderItem_Id { get; set; }
        public int Returned_Quantity { get; set; }
    }


}
