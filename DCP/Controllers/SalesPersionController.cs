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
        public async Task<JsonResult> GetSalesPersionDashboardInfo()
        {
            var result = await SalespersonServic.GetSelasPersonNotification();
            return Json(result.Data);
        }
    }
}