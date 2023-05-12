using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGeneratorDTOs.DTOs
{
    public class MasterRouteViewModel
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public string Alias { get; set; }
        public string Parent { get; set; }
        public string TableName { get; set; }
        public string SaveEntryUrl { get; set; }
        public string EditEntryUrl { get; set; }
    }
}
