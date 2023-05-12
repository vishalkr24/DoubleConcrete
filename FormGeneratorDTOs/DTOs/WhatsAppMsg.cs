using System;
using System.Collections.Generic;
using System.Text;

namespace FormGeneratorDTOs.DTOs
{
    public class WhatsAppMsg
    {
        public int formId { get; set; }
        public int action { get; set; }
        public string title { get; set; }
        public string formDescription { get; set; }
        public int userID { get; set; }
        public string link { get; set; }
        public string summary_link { get; set; }
        public string rec_link { get; set; }
        public int groupID { get; set; }
        public string phoneNumber { get; set; }
        public string numberlist { get; set; }
        public string sender{ get; set; }
        public int whatsapp { get; set; }
        public int crudNotify { get; set; }
        public string record_id { get; set; }
        public string custommsg { get; set; }
        public string NotificationColumn { get; set; }
    }
}
