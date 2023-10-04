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



    }
}