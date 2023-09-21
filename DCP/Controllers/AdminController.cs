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

namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize]
    public class AdminController : BaseController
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
        public async Task<ActionResult> GetSingleContract(string ContractId)
        {
            var result = await adminService.GetSingleContract(ContractId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateContractStatus(string ContractId, string Status)
        {
            var result = await adminService.UpdateContractStatus(ContractId, Status);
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
        public async Task<ActionResult> GetContractHeaderData(int id)
        {

            var result = await adminService.getHeaderData(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetContractMaterials(string ContractId, bool filterByContactPerson = false)
        {
            var result = await adminService.GetContractMaterials(ContractId, filterByContactPerson);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetMachineList(int pumpType)
        {

            var result = await adminService.GetMachineList(pumpType);
            return Json(result);
        }
        [HttpPost]
        public async Task<ActionResult> GetMachinePreperOperatorList(int machineId)
        {

            var result = await adminService.GetMachinePreperOperatorList(machineId);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> updateDispatch(CalendarDispatch data)
        {
            var result = await adminService.updateDispatch(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> DispatchAll(CalendarDispatchAll data)
        {
            var result = await adminService.DispatchAll(data);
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

        [HttpPost]
        public async Task<ActionResult> GetCalendarTicketDetails(CalendarTicketRequestModal data)
        {
            if (ModelState.IsValid)
            {
                return Json(await adminService.GetCalendarTicketDetails(data));
            }
            return Json(new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest });
        }

        [HttpPost]
        public async Task<ActionResult> CreateDispatchLog(CalendarDipatchModal data)
        {
            var result = await adminService.CreateDispatchLog(data);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetDispatchLog(string startDate)
        {
            var result = await adminService.GetDispatchLog(Convert.ToDateTime(startDate));
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> RemoveFromCalendarMasters(CalendarDipatchModal data)
        {
            var result = await adminService.UpdateCalendarMasters(data, 1);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> RemoveFromDispatchLog(CalendarDipatchModal data)
        {
            var result = await adminService.UpdateCalendarMasters(data, 2);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetCalendarPerMachineView(CalendarPerMachineRequestModal data)
        {
            if (ModelState.IsValid)
            {
                return Json(await adminService.GetCalendarPerMachineView(data));
            }
            return Json(new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest });
        }

        [HttpPost]
        public async Task<ActionResult> GetItemMaster(GenerateDynamicFormData data)
        {
            var locationListData = await adminService.GetItemMaster(data);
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
        public async Task<ActionResult> GetCalendarPerStaffView(CalendarPerMachineRequestModal data)
        {
            if (ModelState.IsValid)
            {
                return Json(await adminService.GetCalendarPerStaffView(data));
            }
            return Json(new AddUpdateDelete() { Status = false, Message = AppMessage.InvaidRequest });
        }


        [HttpPost]
        public async Task<ActionResult> GetAllMachineList(string startDate = null)
        {
            var result = await adminService.GetMachineList();

            if (!string.IsNullOrEmpty(startDate))
            {
                var resultFiltered = await adminService.FilterMachineForCalendar(result.Data, Convert.ToDateTime(startDate));

                return Json(new AddUpdateDelete() { Status = true, Data = resultFiltered.Data });
            }

            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetCalendarStaffList(string startDate = null)
        {
            var operatorList = await authService.GetAllUser(FormRole.Operator);
            var partTimeUsersList = await authService.GetAllUser(FormRole.Part_time);
            var trailerDriverList = await authService.GetAllUser(FormRole.Trailer_driver);

            List<IDictionary<string, object>> users = new List<IDictionary<string, object>>();
            if (operatorList.Status)
            {
                operatorList.Data.ForEach(x => x.Add("Role_Type", FormRole.Operator.ToString()));
                users.AddRange(operatorList.Data);

            }

            if (partTimeUsersList.Status)
            {
                partTimeUsersList.Data.ForEach(x => x.Add("Role_Type", FormRole.Part_time.ToString()));
                users.AddRange(partTimeUsersList.Data);

            }

            if (trailerDriverList.Status)
            {
                trailerDriverList.Data.ForEach(x => x.Add("Role_Type", FormRole.Trailer_driver.ToString()));
                users.AddRange(trailerDriverList.Data);

            }

            
            if (!string.IsNullOrEmpty(startDate))
            {
                var result = await adminService.FilterResourcesForCalendar(users, Convert.ToDateTime(startDate));
                
                return Json(new AddUpdateDelete() { Status = true, Data = result.Data });
            }


            return Json(new AddUpdateDelete() { Status = true, Data = users });
        }


        [HttpPost]
        public async Task<ActionResult> GetStaffCalendarResourceList()
        {
            var users = await authService.GetAllUser(FormRole.Operator, FormRole.Part_time, FormRole.Trailer_driver);
            return Json(new AddUpdateDelete() { Status = true, Data = users.Data });
        }

        [HttpPost]
        public async Task<ActionResult> DeleteTicketRecords(string TicketIds)
        {

            var result = await adminService.DeleteTicketRecords(TicketIds);
            return Json(result);
        }

        [AllowAnonymous]
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeLanguage(int langId, string ReturnUrl)
        {
            switch (langId)
            {
                case 1:
                    ChangeCulture("en", ReturnUrl);
                    break;
                case 2:
                    ChangeCulture("zh-Hant", ReturnUrl);
                    break;
                default:
                    ChangeCulture("en", ReturnUrl);
                    break;
            }

            return RedirectToAction("Index");
        }

        private void ChangeCulture(string lang, string ReturnUrl)
        {
            try
            {
                Response.Cookies.Remove("Language");

                HttpCookie languageCookie = System.Web.HttpContext.Current.Request.Cookies["Language"];

                if (languageCookie == null) languageCookie = new HttpCookie("Language");

                languageCookie.Value = lang;

                languageCookie.Expires = DateTime.Now.AddDays(10);

                Response.SetCookie(languageCookie);

                Response.Redirect(ReturnUrl);
            }
            catch (Exception)
            {

            }
        }

        [HttpPost]
        public async Task<ActionResult> GetPumpCategoryFromContract(int id)
        {
            return Json(await adminService.GetPumpCategoryFromContract(id));
        }

        [HttpPost]
        public async Task<ActionResult> UpdateTicketStatus(int TicketId, string Status)
        {
            return Json(await adminService.UpdateTicketStatus(TicketId, Status));
        }
    }
}