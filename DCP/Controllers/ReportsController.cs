using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.DTO.FormAPI;
using DCP.Security;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DCP.DTO.Contract;
using DCP.DTO.Calendar;
using DCP.DTO.Invoice;

namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize]
    public class ReportsController : BaseController
    {

        private readonly IAuthService authService;
        private readonly IAdminService adminService;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IReportsService reportsService;

        // GET: Admin
        public ReportsController(IAuthService authService, IAdminService adminService, IFormAPIRepository formAPIRepository, IReportsService reportsService)
        {

            this.authService = authService;
            this.adminService = adminService;
            this.formAPIRepository = formAPIRepository;
            this.reportsService = reportsService;
        }

        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> GetSingleReportDetails(string id)
        {
            var result = await reportsService.GetSingleReportDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateClaimStatus(string Claim_Id, string Status)
        {
            var result = await reportsService.UpdateClaimStatus(Claim_Id, Status);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetClaimTransactionReport(GenerateDynamicFormData data)
        {
            var claimTransactionData = await reportsService.GetClaimTransactionReport(data);
            var claimTransactionList = claimTransactionData.Data;
            double last_page = 0;
            if (claimTransactionList != null && claimTransactionList.Count() > 0)
            {
                var singData = claimTransactionList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = claimTransactionList, last_page });
        }

        [HttpPost]
        public async Task<ActionResult> GetGasRefillTransactionReport(GenerateDynamicFormData data)
        {
            var gasRefillTransactionData = await reportsService.GetGasRefillTransactionReport(data);
            var gasRefillTransactionList = gasRefillTransactionData.Data;
            double last_page = 0;
            if (gasRefillTransactionList != null && gasRefillTransactionList.Count() > 0)
            {
                var singData = gasRefillTransactionList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = gasRefillTransactionList, last_page });
        }


        [HttpPost]
        public async Task<ActionResult> GetRepairTransactionReport(GenerateDynamicFormData data)
        {
            var gasRepairTransactionData = await reportsService.GetRepairTransactionReport(data);
            var gasRepairTransactionList = gasRepairTransactionData.Data;
            double last_page = 0;
            if (gasRepairTransactionList != null && gasRepairTransactionList.Count() > 0)
            {
                var singData = gasRepairTransactionList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = gasRepairTransactionList, last_page });
        }


        [HttpPost]
        public async Task<ActionResult> GenerateReportInExcel(int ReportId, string FromDate, string ToDate)
        {
            var wbook = new XLWorkbook();

            if (ReportId == 1)
            {
                // ticket Summary Report
                var ws = await GenerateTicketSummaryReport(wbook, FromDate, ToDate);
            }

            if (ReportId == 2)
            {
                // Pump Machine
                try
                {
                    var ws = await GeneratePumpMachineReport(wbook, FromDate, ToDate);
                }
                catch (Exception ex)
                {

                }

            }

            if (ReportId == 4)
            {
                // Pump Machine
                try
                {
                    var ws = await GenerateOperatorWorkloadReport(wbook, FromDate, ToDate);
                }
                catch (Exception ex)
                {

                }

            }

            foreach (var ws in wbook.Worksheets)
            {
                ws.Row(1).Height = 24;
                ws.Columns().Width = 17;
            }

            string uid = Guid.NewGuid().ToString();

            string folderPath = Server.MapPath("~/Reports/" + DateTime.Now.ToString("dd-MM-yyyy") + "/");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            wbook.SaveAs(Server.MapPath("~/Reports/" + DateTime.Now.ToString("dd-MM-yyyy") + "/" + uid + "_reports.xlsx"));

            return Json("/Reports/" + DateTime.Now.ToString("dd-MM-yyyy") + "/" + uid + "_reports.xlsx");
        }

        #region reports worksheet generation
        private async Task<IXLWorksheet> GenerateTicketSummaryReport(IXLWorkbook wbook, string FromDate, string ToDate)
        {
            var ws = wbook.AddWorksheet("Ticket Summary");
            ws.Cell(1, 1).Value = "工作單號";
            ws.Cell(1, 2).Value = "狀態";
            ws.Cell(1, 3).Value = "客戶名稱";
            ws.Cell(1, 4).Value = "合約編號";
            ws.Cell(1, 5).Value = "工作日期";
            ws.Cell(1, 6).Value = "地盤名稱";
            ws.Cell(1, 7).Value = "地盤地址";
            ws.Cell(1, 8).Value = "實際泵機類型";
            ws.Cell(1, 9).Value = "泵機號碼";
            ws.Cell(1, 10).Value = "機手名稱";
            ws.Cell(1, 11).Value = "拖車手名稱";
            ws.Cell(1, 12).Value = "駁喉工數目";
            ws.Cell(1, 13).Value = "駁喉工名稱";
            ws.Cell(1, 14).Value = "客戶認可";
            ws.Cell(1, 15).Value = "落石數量(M3)";
            ws.Cell(1, 16).Value = "需要加油?";
            ws.Cell(1, 17).Value = "需要尿素?";
            ws.Cell(1, 18).Value = "需要廢油?";
            ws.Cell(1, 19).Value = "需要潤滑劑? ";
            ws.Cell(1, 20).Value = "壞機";
            ws.Cell(1, 21).Value = "塞喉";
            ws.Cell(1, 22).Value = "爆喉";

            var data = (await reportsService.GetTicketSummaryReport(FromDate, ToDate)).Data as List<IDictionary<string, object>>;

            for (int i = 0; i < data.Count; i++)
            {
                ws.Cell(i + 2, 1).Value = data[i]["Ticket_No"]?.ToString();
                ws.Cell(i + 2, 2).Value = data[i]["Status"]?.ToString();
                ws.Cell(i + 2, 3).Value = data[i]["Customer_Name"]?.ToString();
                ws.Cell(i + 2, 4).Value = data[i]["Contract_Ref"]?.ToString();
                ws.Cell(i + 2, 5).Value = data[i]["Start_Date"]?.ToString();
                ws.Cell(i + 2, 6).Value = data[i]["Site_Name"]?.ToString();
                ws.Cell(i + 2, 7).Value = data[i]["Site_Address"]?.ToString();
                ws.Cell(i + 2, 8).Value = data[i]["Pump_Type"]?.ToString();
                ws.Cell(i + 2, 9).Value = data[i]["Pump_Number"]?.ToString();

                ws.Cell(i + 2, 10).Value = data[i]["Operator_Name"]?.ToString();
                ws.Cell(i + 2, 11).Value = data[i]["Trailer_Name"]?.ToString();

                ws.Cell(i + 2, 12).Value = data[i]["Number_of_part_time"]?.ToString();
                ws.Cell(i + 2, 13).Value = data[i]["PartTimeFixerName"]?.ToString();
                ws.Cell(i + 2, 14).Value = data[i]["Client_Endorse"]?.ToString();
                ws.Cell(i + 2, 15).Value = data[i]["Stone_quantity"]?.ToString();
                ws.Cell(i + 2, 16).Value = data[i]["Operator_Report_Gas_Refill"]?.ToString();
                ws.Cell(i + 2, 17).Value = data[i]["Operator_Report_Urine_Refill"]?.ToString();
                ws.Cell(i + 2, 18).Value = data[i]["Operator_Report_Waste_Oil"]?.ToString();
                ws.Cell(i + 2, 19).Value = data[i]["Operator_Report_Lubricant"]?.ToString();
                ws.Cell(i + 2, 20).Value = data[i]["Broken"]?.ToString();
                ws.Cell(i + 2, 21).Value = data[i]["Broken_Pipe"]?.ToString();
                ws.Cell(i + 2, 22).Value = data[i]["Stuck_Pipe"]?.ToString();
                for (int j = 1; j <= 22; j++)
                {
                    ws.Cell(i + 2, j).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
            }

            for (int i = 1; i <= 22; i++)
            {
                ws.Cell(1, i).Style.Fill.BackgroundColor = XLColor.GoldenYellow;
                ws.Cell(1, i).Style.Font.Bold = true;
                ws.Cell(1, i).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(1, i).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(1, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            return ws;
        }
        private async Task<IXLWorksheet> GeneratePumpMachineReport(IXLWorkbook wbook, string FromDate, string ToDate)
        {
            var ws = wbook.AddWorksheet("Pump Machine");
            ws.Cell(1, 1).Value = "泵機類型";
            ws.Cell(1, 2).Value = "泵機號碼";
            ws.Cell(1, 3).Value = "狀態";
            ws.Cell(1, 4).Value = "購置年份";
            ws.Cell(1, 5).Value = "最近車輛驗車日期";
            ws.Cell(1, 6).Value = "建議機手";
            ws.Cell(1, 7).Value = "證書";
            ws.Cell(1, 8).Value = "證書到期日";

            var data = (await reportsService.GetPumpMachineReport(FromDate, ToDate)).Data as List<IDictionary<string, object>>;

            for (int i = 0; i < data.Count; i++)
            {
                ws.Cell(i + 2, 1).Value = data[i]["Pump_Type"]?.ToString();
                ws.Cell(i + 2, 2).Value = data[i]["Pump_Number"]?.ToString();
                ws.Cell(i + 2, 3).Value = data[i]["Repair_Status"]?.ToString();
                ws.Cell(i + 2, 4).Value = data[i]["Year_Of_Purchase"]?.ToString();
                ws.Cell(i + 2, 5).Value = data[i]["Vehicle_Inspection_Date"]?.ToString();
                ws.Cell(i + 2, 6).Value = data[i]["Prefer_Operator"]?.ToString();
                ws.Cell(i + 2, 7).Value = data[i]["Machine_Certificates"]?.ToString();
                ws.Cell(i + 2, 8).Value = data[i]["Machine_Certificates_Exp"]?.ToString();

                for (int j = 1; j <= 8; j++)
                {
                    ws.Cell(i + 2, j).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
            }

            for (int i = 1; i <= 8; i++)
            {
                ws.Cell(1, i).Style.Fill.BackgroundColor = XLColor.GoldenYellow;
                ws.Cell(1, i).Style.Font.Bold = true;
                ws.Cell(1, i).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(1, i).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(1, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            return ws;
        }
        private async Task<IXLWorksheet> GenerateOperatorWorkloadReport(IXLWorkbook wbook, string FromDate, string ToDate)
        {
            var ws = wbook.AddWorksheet("Pump Machine");
            ws.Cell(1, 1).Value = "機手簡稱";
            ws.Cell(1, 2).Value = "機手名稱";

            ws.Cell(1, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.GoldenYellow;
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(1, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            ws.Cell(1, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Cell(1, 2).Style.Fill.BackgroundColor = XLColor.GoldenYellow;
            ws.Cell(1, 2).Style.Font.Bold = true;
            ws.Cell(1, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell(1, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(1, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            var data = (await reportsService.GetOperatorWorkloadReport(FromDate, ToDate)).Data as List<IDictionary<string, object>>;

            List<IDictionary<string, string>> finalResult = new List<IDictionary<string, string>>();

            DateTime TempDate = Convert.ToDateTime(FromDate);

            int colCounter = 3;
            while (TempDate <= Convert.ToDateTime(ToDate))
            {
                ws.Cell(1, colCounter).Value = TempDate.ToString("MMM dd");
                ws.Cell(1, colCounter).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(1, colCounter).Style.Fill.BackgroundColor = XLColor.GoldenYellow;
                ws.Cell(1, colCounter).Style.Font.Bold = true;
                ws.Cell(1, colCounter).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(1, colCounter).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(1, colCounter).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                colCounter++;
                TempDate = TempDate.AddDays(1);
            }


            for (int i = 0; i < data.Count; i++)
            {
                ws.Cell(i + 2, 1).Value = data[i]["English_Name"]?.ToString();
                ws.Cell(i + 2, 2).Value = data[i]["Chinese_Name"]?.ToString();

                ws.Cell(i + 2, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(i + 2, 1).Style.Fill.BackgroundColor = XLColor.GoldenYellow;
                ws.Cell(i + 2, 1).Style.Font.Bold = true;
                ws.Cell(i + 2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(i + 2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(i + 2, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                ws.Cell(i + 2, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(i + 2, 2).Style.Fill.BackgroundColor = XLColor.GoldenYellow;
                ws.Cell(i + 2, 2).Style.Font.Bold = true;
                ws.Cell(i + 2, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(i + 2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(i + 2, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                var tempData = (data[i]["DispatchLog"] as IDictionary<string, object>);
                
                colCounter = 3;
                for(int j = 0; j < tempData.Count(); j++)
                {
                    string key = tempData.Keys.ToList()[j];
                    ws.Cell(i + 2, colCounter).Value = tempData[key]?.ToString()??"";
                    ws.Cell(i + 2, colCounter).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Cell(i + 2, colCounter).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    colCounter++;
                }

            }

            return ws;
        }

        #endregion
    }
}