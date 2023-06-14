using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DCP.Models
{
    public class Authenticate
    {
        [Required(ErrorMessage ="Please Enter Email!!")]
        //[EmailAddress(ErrorMessage = "Please Enter Valid Email!!")]
        public string Email  { get; set; }
        [Required(ErrorMessage = "Please Enter Password!!")]
        public string Password { get; set; }
        //public bool RememberMe { get; set; }
    }

    public class PhoneAuthenticateModel
    {
        [Required(ErrorMessage = "Please Enter Phone!!")]
        [Phone(ErrorMessage = "Please Enter Valid Phone!!")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Please Enter Password!!")]
        public string Password { get; set; }
        //public bool RememberMe { get; set; }
    }
}