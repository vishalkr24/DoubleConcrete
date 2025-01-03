using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Whatsapp
{
    public static class DispatchTemplates
    {
        public static string ClientEndorseTemplateString =
            $@"Client endorsed for ticket: <ticket_no>";

        public static string OperatorTemplateString = 
            $@"你好, <staff_name>
日期： <ticket_work_date>
客戶： <customer_company>
地盤： <site_name> <site_location>
地盤聯絡人: <site_contact_person_phone>
工作內容：開機
時間： <ticket_start_time>
機號： <pump_machine_number>
駁喉工：<number_of_parttime> 
<parttime_list>";

        public static string PipeFixerTemplate1 =
            $@"你好, <staff_name>
日期： <ticket_work_date>
客戶： <customer_company>
地盤： <site_name> <site_location>
地盤聯絡人: <site_contact_person_phone>
工作內容：駁預備喉
時間： <ticket_start_time>
機號： <pump_machine_number>
駁喉工：<number_of_parttime> 
<parttime_list>";

        public static string PipeFixerTemplate2 =
            $@"你好, <staff_name>
日期： <ticket_work_date>
客戶： <customer_company>
地盤： <site_name> <site_location>
地盤聯絡人: <site_contact_person_phone>
工作內容：石屎駁喉
時間： <ticket_start_time>
機號： <pump_machine_number>
駁喉工：<number_of_parttime>
<parttime_list>";
    }
}
