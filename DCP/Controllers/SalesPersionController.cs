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
    public class SalesPersionController : BaseController
    {

        private readonly IAuthService authService;
        private readonly ISalespersonService SalespersonServic;
        private readonly IFormAPIRepository formAPIRepository;


        // GET: Admin
        public SalesPersionController(IAuthService authService, ISalespersonService SalespersonServic, IFormAPIRepository formAPIRepository)
        {

            this.authService = authService;
            this.SalespersonServic = SalespersonServic;
            this.formAPIRepository = formAPIRepository;

        }


        // GET: SellsPersion
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> GetTicketDetails(GenerateDynamicFormData data)
        {
            var locationListData = await SalespersonServic.GetTicketDetails(data);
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
        public async Task<JsonResult> GetSalesPersionDashboardInfo()
        {
            var result = await SalespersonServic.GetSelasPersonNotification();
            return Json(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult> GetAllContractsList()
        {
            
            var result = await SalespersonServic.GetAllContractsList();
            return Json(result.Data);
        }
    }
}