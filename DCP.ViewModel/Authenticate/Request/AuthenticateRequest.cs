using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.ViewModel.Authenticate.Request
{
    public class AuthenticateRequest
    {
        [Required (ErrorMessage ="Please enter User Id")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Please enter Password")]
        public string? Password { get; set; }
    }
}
