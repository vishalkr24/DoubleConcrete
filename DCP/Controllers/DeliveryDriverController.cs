using DCP.DTO.Common;
using DCP.DTO.Contract;
using DCP.DTO.DeliveryDriver;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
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
        public async Task<JsonResult> GetUserDetails()
        {

            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await DeliveryDriverService.GetUserDetails(identity);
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
        public async Task<ActionResult> SaveDeilivery(OperatorItems items ,DateTime date)
        {

            var result = await DeliveryDriverService.SaveDeliveryItems(items,date);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> UpdateDeilivery(OperatorItemsUpdate items)
        {

            var result = await DeliveryDriverService.UpdateDeliveryItems(items);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClientEndorseAllDelivery(string TicketId)
        {

            var result = await DeliveryDriverService.ClientEndorseAllDelivery(TicketId);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> ClientEndorseAllReturn(string TicketId)
        {

            var result = await DeliveryDriverService.ClientEndorseAllReturn(TicketId);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> SaveReturnItems(ReturnItems items, DateTime date)
        {

            var result = await DeliveryDriverService.SaveReturnItems(items,date);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateReturnItems(ReturnItemsUpdate items)
        {

            var result = await DeliveryDriverService.UpdateReturnItems(items);
            return Json(result);
        }
        


        [HttpPost]
        public async Task<ActionResult> GetClientEndorseDelivery(int id)
        {

            var result = await DeliveryDriverService.GetClientEndorseListForDelivery(id);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetClientEndorseReturn(int id)
        {

            var result = await DeliveryDriverService.GetClientEndorseListForReturn(id);
            return Json(result);
        }



        [HttpPost]
        public async Task<ActionResult> GetReturnedItemsByLogId(ClientEndorseData data)                                                                                     
        {

            var result = await DeliveryDriverService.GetReturnedItemsByLogId(data.LogId, data.id);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetClientEndorseDetails(int id)
        {

            var result = await DeliveryDriverService.GetClientEndorseDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetEndorseFormDetails(int id)
        {
            var result = await DeliveryDriverService.GetEndorseFormDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetdeliveryItemsByLogId(ClientEndorseData data)
        {

            var result = await DeliveryDriverService.GetdeliveryItemsByLogId(data.LogId, data.id);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> SaveClienEndorse(DeliveryReturnEndorse data)
        {

            var result = await DeliveryDriverService.SaveClienEndorse(data);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> GetClientEndorseDeliveryLog(int id)
        {

            var result = await DeliveryDriverService.GetPipeDeliveryClientEndorseLog(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetClientEndorseReturnLog(int id)
        {

            var result = await DeliveryDriverService.GetPipeReturnClientEndorseLog(id);
            return Json(result);
        }


    }
}