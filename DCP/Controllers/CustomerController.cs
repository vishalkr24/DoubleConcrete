using DCP.DTO.Common;
using DCP.DTO.Contract;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using FormGeneratorDTOs.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace DCP.Controllers
{
    public class CustomerController : BaseController
    {
        // GET: Operator


        private readonly IAuthService authService;
        private readonly ICustomerService customerService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public CustomerController(IAuthService authService, IFormAPIRepository formAPIRepository, ICustomerService customerService)
        {

            this.authService = authService;
            this.customerService = customerService;
            this.formAPIRepository = formAPIRepository;

        }

        public ActionResult Index()
        {
            return View();
        }


        public ActionResult workHistory()
        {
            return View();
        }


        [HttpPost]
        public async Task<JsonResult> GetCustomerDashboardInfo()
        {
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await customerService.GetCustomerNotification(identity);
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult> GetCustomerTicketMaster(GenerateDynamicFormData data)
        {
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var locationListData = await customerService.GetCustomerTicketMaster(data, identity);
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
        public async Task<ActionResult> GetTicketDetails(int id)
        {

            var result = await customerService.GetTicketDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClaimTicket(int id)
        {

            var result = await customerService.ClaimTicket(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> OperationStart(int id)
        {

            var result = await customerService.OperationStrat(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> OperationFnish(int id)
        {
            var result = await customerService.OperationFnish(id);
            return Json(result);
        }

        


        [HttpPost]
        public async Task<ActionResult> GetEndorseFormDetails(int id)
        {

            var result = await customerService.GetEndorseFormDetails(id);
            return Json(result);
        }


    }
}