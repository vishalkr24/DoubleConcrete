using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Payment
{
    public class PaymentTrackerViewModel
    {
        [Required]
        public string ORDER_NO { get; set; }
        public string PAYMENT_ID { get; set; }
        public string REQUEST_DATA { get; set; }
        public string REQUEST_DATETIME { get; set; }
        public string RESPONSE_DATA { get; set; }
        public string RESPONSE_DATETIME { get; set; }
    }
}
