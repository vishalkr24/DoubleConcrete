using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Payment
{
    public class OrderRequestViewModel
    {
        [Required]
        public int PACKAGE_ID { get; set; }
    }
}
