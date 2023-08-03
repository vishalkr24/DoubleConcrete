using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.DeliveryDriver
{
    public  class DeliveryItems
    {
        public int ItemsDeliveryId { get; set; }
        public int ItemId { get; set; }
        public int DeliveryQuantity { get; set; }
    }

    public class ReturnItems
    {
        public int ItemsDeliveryId { get; set; }
        public int ItemId { get; set; }
        public int ReturnQuantity { get; set; }
    }


}
