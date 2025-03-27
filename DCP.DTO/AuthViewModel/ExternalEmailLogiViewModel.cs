using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.AuthViewModel
{
    public class ExternalEmailLogiViewModel
    {
        [Required]
        public string Email { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        public string User_Name { get; set; }
    }

    public class GuestUserViewModel
    {
        [Required]
        public string UserName { get; set; }
    }
}
