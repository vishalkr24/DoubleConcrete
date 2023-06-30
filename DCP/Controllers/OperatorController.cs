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
    public class OperatorController : Controller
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
        public async Task<JsonResult> GetOperatorDashboardInfo()
        {
            var result = await OperatorService.GetOperatorNotification();
            return Json(result.Data);
        }

    }
}