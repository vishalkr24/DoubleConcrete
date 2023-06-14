using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Notification
{
    public class NotificationMasterViewModel
    {
        public string N_TITLE { get; set; }
        public string N_FROM_USER { get; set; }
        public string N_TO_USER { get; set; }
        public int Id { get; set; }
        public string formGroupKey { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        public string N_CODE { get; set; }
        public string N_TYPE_DESC { get; set; }
        public string N_DESC_ENG { get; set; }
        public string N_DESC_SC { get; set; }
        public string N_DESC_TC { get; set; }
        public string N_TYPE { get; set; }
        public string N_TAG { get; set; }
        public string N_STATUS { get; set; }
        public string N_ACTION1 { get; set; }
        public string N_ACTION1_LINK { get; set; }
        public object N_ACTION2 { get; set; }
        public string N_ACTION2_LINK { get; set; }
    }
    public class NotificationViewModel
    {
        public string NOTIFY_CODE { get; set; }
        public string FROM_USER_ID { get; set; }
        public string TO_USER_ID { get; set; }
        public string NOTIFY_TEXT_ENG { get; set; }
        public string NOTIFY_TEXT_SC { get; set; }
        public string NOTIFY_TEXT_TC { get; set; }
        public string PAYLOAD { get; set; }
        public string NOTIFY_STATUS { get; set; }
    }
}
