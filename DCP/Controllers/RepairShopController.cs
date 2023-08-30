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
        public async Task<ActionResult> GetDashboardInfo(GenerateDynamicFormData data)
        {
            var locationListData = await RepairShoprService.GetNotification(data);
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
        public async Task<JsonResult> GetUserDetails()
        {

            UserIdentity userIdentity = new UserIdentity();
            var identity = userIdentity.GetUserId();
            var result = await RepairShoprService.GetUserDetails(identity);
            return Json(result.Data);
        }

        


        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(int id)
        {

            var result = await RepairShoprService.GetTicketDetails(id);
            return Json(result);
        }

    }
}