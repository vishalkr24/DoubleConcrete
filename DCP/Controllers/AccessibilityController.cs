using DCP.DTO.Common;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MOODIES_CARE.Controllers
{
    [Authorize]
    public class AccessibilityController : Controller
    {
        private readonly IAuthService authService;
        private readonly IAdminService adminService;

        public AccessibilityController(IAuthService authService, IAdminService adminService)
        {
            this.authService = authService;
            this.adminService = adminService;
        }

        [HttpPost]
        public async Task<ActionResult> GetAccessibilityData()
        {
            UserIdentity userIdentity = new UserIdentity();
            var result = await adminService.GetAccessibilityData(userIdentity.Role);
            return Json(new { result });
        }
    }
}