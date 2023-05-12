using System;
using System.Collections.Generic;
using System.Text;

namespace FormGeneratorDTOs.DTOs
{
    public class Folder_Form_Tag
    {
        public int action { get; set; }
        public int created_by { get; set; }
        public string foldertags { get; set; }
       public string personalfoldertags { get; set; }
       public string sharedfoldertags { get; set; }
       public string pvtTags { get; set; }
       public string publicOpenTags { get; set; }
       public string marketplaceTags { get; set; }
       
    }
}
