using System;
using System.Collections.Generic;
using System.Text;

namespace FormGeneratorDTOs.DTOs
{
  public  class Application_Roles : CommonClass
    {
        public int applicationId { get; set; }

        public int userId { get; set; }

        public int role { get; set; }

        public string username { get; set; }

        public string contactTag { get; set; }

        public string user_role { get; set; }
    }
}
