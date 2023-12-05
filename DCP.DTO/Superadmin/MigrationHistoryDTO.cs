using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Superadmin
{
    public class MigrationHistoryDTO
    {
        public string Excel_Path { get; set; }
        public string Is_Rolled_Back { get; set; }
        public string Migration_Response { get; set; }
        public DateTime Response_Time { get; set; }
        public string SavePointName { get; set; }
    }

}
