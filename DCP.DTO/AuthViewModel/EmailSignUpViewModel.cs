using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.AuthViewModel
{
    public class MoodiesEmailSignUpViewModel
    {
        [Required]
        public string USER_NAME { get; set; }
        [Required]
        [EmailAddress]
        public string USER_EMAIL { get; set; }
        [Required]
        public string USER_PASSWORD { get; set; }
        [Required]
        public string M_SEX { get; set; }
        [Required]
        public string M_AGE_RANGE { get; set; }
        [Required]
        public string M_NICK_NAME { get; set; }
        public bool IS_EXTERNAL_SIGNUP { get; set; }
        [DataType(DataType.Date)]
        public DateTime? M_DOB { get; set; }
    }
    public class MoodiesPhoneSignUpViewModel
    {
        [Required]
        public string USER_NAME { get; set; }
        [Required]
        [Phone]
        public string USER_PHONE { get; set; }
        [Required]
        public string USER_PASSWORD { get; set; }
        [Required]
        public string M_SEX { get; set; }
        [Required]
        public string M_AGE_RANGE { get; set; }
        [Required]
        public string M_NICK_NAME { get; set; }
        public bool IS_EXTERNAL_SIGNUP { get; set; }
        [DataType(DataType.Date)]
        public DateTime? M_DOB { get; set; }
    }
}
