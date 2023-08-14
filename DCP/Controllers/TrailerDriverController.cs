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
    public class TrailerDriverController : BaseController
    {
        // GET: Operator


        private readonly IAuthService authService;
        private readonly ITrailerDriverService TrailerDriverService;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public TrailerDriverController(IAuthService authService, ITrailerDriverService TrailerDriverService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.TrailerDriverService = TrailerDriverService;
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
            var result = await TrailerDriverService.GetOperatorNotification();
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(int id)
        {

            var result = await TrailerDriverService.GetTicketDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClaimTicket(int id)
        {

            var result = await TrailerDriverService.ClaimTicket(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> OperationStart(int id)
        {

            var result = await TrailerDriverService.OperationStrat(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> OperationFnish(int id)
        {
            var result = await TrailerDriverService.OperationFnish(id);
            return Json(result);
        }

        


        [HttpPost]
        public async Task<ActionResult> GetEndorseFormDetails(int id)
        {

            var result = await TrailerDriverService.GetEndorseFormDetails(id);
            return Json(result);
        }


    }
}