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
    public class InvoiceController : BaseController
    {

        private readonly IAuthService authService;
        private readonly IAdminService adminService;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IInvoiceService invoiceService;


        // GET: Admin
        public InvoiceController(IAuthService authService, IAdminService adminService, IFormAPIRepository formAPIRepository, IInvoiceService invoiceService)
        {

            this.authService = authService;
            this.adminService = adminService;
            this.formAPIRepository = formAPIRepository;
            this.invoiceService = invoiceService;
        }

        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> GetAllCustomers()
        {
            var result = await invoiceService.GetAllCustomers();
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllContracts(string ClientId)
        {
            var result = await invoiceService.GetAllContractsByClient(ClientId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllPipeDetailItems(GenerateDynamicFormData data, string ContractId)
        {
            var locationListData = await invoiceService.GetAllPipeDetailItems(data, ContractId);
            var locationList = locationListData.Data;
            double last_page = 0;
            if (locationList != null && locationList.Count() > 0)
            {
                var singData = locationList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = locationList, last_page });
        }

        [HttpPost]
        public async Task<ActionResult> GetAllInvoiceItems(GenerateDynamicFormData data, string customer, DateTime? fromDate, DateTime? toDate)
        {
            var locationListData = await invoiceService.GetAllInvoiceItems(data, customer, fromDate, toDate);
            var locationList = locationListData.Data;
            double last_page = 0;
            if (locationList != null && locationList.Count() > 0)
            {
                var singData = locationList.FirstOrDefault();
                var total_records = Convert.ToInt32(singData.Where(x => x.Key == "total_records").FirstOrDefault().Value);
                var size = Convert.ToInt32(singData.Where(x => x.Key == "size").FirstOrDefault().Value);
                double paging = (double)total_records / size;
                last_page = Math.Floor(paging) + 1;
            }

            return Json(new { data = locationList, last_page });
        }

        [HttpPost]
        public async Task<ActionResult> GenerateInvoiceNumber()
        {
            var result = await invoiceService.GenerateInvoiceNumber();
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> DeleteInvoiceRows(string Ids)
        {
            var result = await invoiceService.DeleteInvoiceRows(Ids);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateNewInvoicePDf(InvoicePDFViewModel model)
        {
            model.invoice.Created_By_User_Id = User.Identity.Name;

            var result = await invoiceService.CreateNewInvoicePDf(model);

            return Json(result);
        }

        public ActionResult InvoicePdf(InvoicePDFViewModel model)
        {
            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> GetsingleInvoiceItem(string id)
        {
            var result = await invoiceService.GetSingleInvoiceItem(id);
            
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateInvoiceStatus(string id, string Status)
        {
            var result = await invoiceService.UpdateInvoiceStatus(id, Status);

            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateInvoiceItem(InvoiceMaster model, string Status)
        {
            var result = await invoiceService.UpdateInvoiceItem(model, Status);

            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateInvoice(List<InvoiceMaster> model)
        {
            var result = await invoiceService.CreateInvoice(model);
            return Json(result);
        }


    }
}