using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.DTO.Whatsapp
{
    public static class DispatchTemplates
    {
        public static string OperatorTemplateString = 
            $@"你好, <staff_name>\n
                日期： <ticket_work_date>\n
                客戶： <customer_company>\n
                地盤： <site_name> <site_location>\n
                工作內容：開機 \n
                時間： <ticket_start_time>\n
                機號： <pump_machine_number>\n
                駁喉工：<number_of_parttime> \n
                <parttime_list>";

        public static string PipeFixerTemplate1 =
            $@"你好, <staff_name>\n
                日期： <ticket_work_date>\n
                客戶： <customer_company>\n
                地盤： <site_name> <site_location>\n
                工作內容：駁預備喉
                時間： <ticket_start_time>\n
                機號： <pump_machine_number>\n
                駁喉工：<number_of_parttime> \n
                <parttime_list>";

        public static string PipeFixerTemplate2 =
            $@"你好, <staff_name>\n
                日期： <ticket_work_date>\n
                客戶： <customer_company>\n
                地盤： <site_name> <site_location>\n
                工作內容：石屎駁喉
                時間： <ticket_start_time>\n
                機號： <pump_machine_number>\n
                駁喉工：<number_of_parttime> \n
                <parttime_list>";
    }
}
