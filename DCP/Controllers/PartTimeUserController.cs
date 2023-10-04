using DCP.DTO.Common;
using DCP.DTO.Contract;
using DCP.DTO.PartTime;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using FormGeneratorDTOs.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace DCP.Controllers
{
    public class PartTimeUserController : BaseController
    {
        // GET: Operator


        private readonly IAuthService authService;
        private readonly IParttimeUserService ParttimeUserService;
        private readonly IFormAPIRepository formAPIRepository;



        // GET: Admin
        public PartTimeUserController(IAuthService authService, IParttimeUserService ParttimeUserService, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.ParttimeUserService = ParttimeUserService;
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
        public async Task<ActionResult> GetPartTimeTicketMaster(GenerateDynamicFormData data)
        {
            var locationListData = await ParttimeUserService.GetPartTimeTicketMaster(data);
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
        public async Task<JsonResult> GetDashboardInfo()
        {
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();

            var result = await ParttimeUserService.GetPattimeNotification(identity);
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<JsonResult> GetUserDetails()
        {

            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await ParttimeUserService.GetUserDetails(identity);
            return Json(result.Data);
        }



        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(int id)
        {            
            var result = await ParttimeUserService.GetTicketDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketOtherFormDetails(int id)
        {
            var result = await ParttimeUserService.GetTicketOtherFormDetails(id);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> GetParttimedetailsbyTicketId(int id)
        {
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await ParttimeUserService.GetParttimedetailsbyTicketId(id , identity);
            return Json(result);
        }


        [HttpPost]
        public async Task<ActionResult> ClaimTicketParttime(int id)
        {

            var result = await ParttimeUserService.ClaimTicketParttime(id);
            return Json(result);
        }




        [HttpPost]
        public async Task<ActionResult> OperationStart(int id)
        {
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await ParttimeUserService.OperationStrat(id, identity);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> OperationFnish(int id)
        {
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await ParttimeUserService.OperationFnish(id, identity);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> SaveParttimeData(ParttimeData Data)
        {
           
            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await ParttimeUserService.SavePartTimeData(Data, identity);
            return Json(result);
        }

    }
}