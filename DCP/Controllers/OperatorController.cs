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
    public class OperatorController : BaseController
    {
        // GET: Operator


        private readonly IAuthService authService;
        private readonly IOperatorService OperatorService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public OperatorController(IAuthService authService, IOperatorService OperatorService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.OperatorService = OperatorService;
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
        public async Task<ActionResult> GetTicketOtherFormDetails(int id)
        {

            var result = await OperatorService.GetTicketOtherFormDetails(id);
            return Json(result);
        }




        [HttpPost]
        public async Task<JsonResult> GetOperatorDashboardInfo()
        {
            var result = await OperatorService.GetOperatorNotification();
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(int id)
        {

            var result = await OperatorService.GetTicketDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClaimTicket(int id)
        {

            var result = await OperatorService.ClaimTicket(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> OperationStart(int id)
        {

            var result = await OperatorService.OperationStrat(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> OperationFnish(int id)
        {
            var result = await OperatorService.OperationFnish(id);
            return Json(result);
        }

            


        [HttpPost]
        public async Task<ActionResult> GetEndorseFormDetails(int id)
        {

            var result = await OperatorService.GetEndorseFormDetails(id);
            return Json(result);
        }


    }
}