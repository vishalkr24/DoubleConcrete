using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Payment
{
    public class OfflinePaymentViewModel
    {
        [Required]
        public string ORDER_NO { get; set; }
        [Required]
        public string RECEIPT_FILE { get; set; }
    }

    public class OfflinePaymentAcceptViewModel
    {
        [Required]
        public string ORDER_NO { get; set; }
    }
}
