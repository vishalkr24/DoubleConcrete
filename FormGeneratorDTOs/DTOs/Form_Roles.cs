using System;
using System.Collections.Generic;
using System.Text;

namespace FormGeneratorDTOs.DTOs
{
   public class Form_Roles : CommonClass
    {
        public int formId { get; set; }
        public int userId { get; set; }
        public int role { get; set; }

        public string userRole { get; set; }

        public string Username { get; set; }

        public string email { get; set; }

        public int groupId { get; set; }

       
    }
}
