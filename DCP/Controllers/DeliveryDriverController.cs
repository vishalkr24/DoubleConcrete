using DCP.DTO.Common;
using DCP.DTO.Contract;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace DCP.Controllers
{
    public class DeliveryDriverController : Controller
    {
        // GET: Operator


        private readonly IAuthService authService;
        private readonly IDeliveryDriverService DeliveryDriverService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public DeliveryDriverController(IAuthService authService, IDeliveryDriverService DeliveryDriverService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.DeliveryDriverService = DeliveryDriverService;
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
        public async Task<JsonResult> GetOperatorDashboardInfo()
        {
            var result = await DeliveryDriverService.GetOperatorNotification();
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(int id)
        {

            var result = await DeliveryDriverService.GetTicketDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClaimTicket(int id)
        {

            var result = await DeliveryDriverService.ClaimTicket(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> OperationStart(int id)
        {

            var result = await DeliveryDriverService.OperationStrat(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> OperationFnish(int id)
        {
            var result = await DeliveryDriverService.OperationFnish(id);
            return Json(result);
        }

        


        [HttpPost]
        public async Task<ActionResult> GetEndorseFormDetails(int id)
        {

            var result = await DeliveryDriverService.GetEndorseFormDetails(id);
            return Json(result);
        }


    }
}