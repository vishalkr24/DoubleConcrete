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
    public class RepairShopController : BaseController
    {
        // GET: Operator


        private readonly IAuthService authService;
        private readonly IRepairShoprService RepairShoprService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public RepairShopController(IAuthService authService, IRepairShoprService RepairShoprService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.RepairShoprService = RepairShoprService;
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
            var result = await RepairShoprService.GetOperatorNotification();
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(int id)
        {

            var result = await RepairShoprService.GetTicketDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClaimTicket(int id)
        {

            var result = await RepairShoprService.ClaimTicket(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> OperationStart(int id)
        {

            var result = await RepairShoprService.OperationStrat(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> OperationFnish(int id)
        {
            var result = await RepairShoprService.OperationFnish(id);
            return Json(result);
        }

        


        [HttpPost]
        public async Task<ActionResult> GetEndorseFormDetails(int id)
        {

            var result = await RepairShoprService.GetEndorseFormDetails(id);
            return Json(result);
        }


    }
}