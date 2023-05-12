using System;
using System.Collections.Generic;
using System.Text;

namespace FormGeneratorDTOs.DTOs
{
  public class form_configurationDTO: CommonClass
    {       
            public int userID { get; set; }
            public int formID { get; set; }
            public string configName { get; set; }
            public string configSettings { get; set; }
            public int Id { get; set; }
    }
}
