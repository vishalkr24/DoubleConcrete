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

namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize]
    public class AdminController : Controller
    {

        private readonly IAuthService authService;
        private readonly IAdminService adminService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public AdminController(IAuthService authService, IAdminService adminService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.adminService = adminService;
            this.formAPIRepository = formAPIRepository;

        }
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> AddContractQuotatationItems(ContractItemTemplModel data)
        {

            var result = await adminService.AddItemsInContract(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> CopyContract(string ContractId)
        {
            var result = await adminService.CopyContract(ContractId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> AddItemsmasterTemplate(AddItemMasterTotemplateModel data)
        {

            var result = await adminService.AddItemsmasterTemplate(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> AddOrderPipeDetails(AddPipeDetailsModel data)
        {

            var result = await adminService.AddOrderPipeDetails(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketOtherFormDetails(int id)
        {

            var result = await adminService.GetTicketOtherFormDetails(id);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetMachineList(int pumpType)
        {

            var result = await adminService.GetMachineList(pumpType);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllSalesPerson()
        {
            var result = await authService.GetAllUser(FormRole.Sales_person);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllOperators()
        {
            var result = await authService.GetAllUser(FormRole.Operator);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllPartTimeUsers()
        {
            var result = await authService.GetAllUser(FormRole.Part_time);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllTrailerDriver()
        {
            var result = await authService.GetAllUser(FormRole.Trailer_driver);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> GetTicketPipeDetailsList(int id)
        {
            var result = await adminService.GetTicketPipeDetailsList(id);
            return Json(result);
        }



    }
}