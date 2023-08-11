using DCP.DTO.Common;
using DCP.DTO.Contract;
using DCP.DTO.DeliveryDriver;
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
    public class DeliveryDriverController : BaseController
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
        public async Task<ActionResult> GetdeliveryItemsByTicketId(int id)
        {

            var result = await DeliveryDriverService.GetdeliveryItems(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> GetReturnItemsByTicketId(int id)
        {

            var result = await DeliveryDriverService.GetReturnItems(id);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> SaveDeilivery(DeliveryItems items ,DateTime date)
        {

            var result = await DeliveryDriverService.SaveDeliveryItems(items,date);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> SaveReturnItems(ReturnItems items, DateTime date)
        {

            var result = await DeliveryDriverService.SaveReturnItems(items,date);
            return Json(result);
        }



    }
}