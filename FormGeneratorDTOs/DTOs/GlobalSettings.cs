using System;
using System.Collections.Generic;
using System.Text;

namespace FormGeneratorDTOs.DTOs
{
   public class GlobalSettings : CommonClass
    {
        public int UserId { get; set; }
        public string type { get; set; }
        public string category { get; set; }
        public string field { get; set; }

        public string value { get; set; }


        public string type2 { get; set; }
        public string category2 { get; set; }
        public string field2 { get; set; }

        public string value2 { get; set; }

        public int status { get; set; }

        public int id { get; set; }
    }
}
