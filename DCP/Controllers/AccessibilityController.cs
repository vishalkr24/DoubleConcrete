using DCP.Controllers;
using DCP.DTO.Common;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MOODIES_CARE.Controllers
{
    [Authorize]
    public class AccessibilityController : BaseController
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

        [HttpPost]
        public async Task<ActionResult> GetPermissionsViewData(string Roles = null)
        {
            var customRoles = "";
            if (!string.IsNullOrEmpty(Roles))
            {
                customRoles = Roles;
            }
            else
            {
                var user = await adminService.GetUser(User.Identity.Name);
                customRoles = user.Data["Role_Id"];
            }

            if (customRoles.Contains(','))
                customRoles = customRoles.Split(',')[0];

            var result = await adminService.GetPermissionsViewData(customRoles);
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> SubmitAccessibilityData(string data)
        {
            var Permissions = JsonConvert.DeserializeObject<List<IDictionary<string, object>>>(data);

            var result = await adminService.SubmitAccessibilityData(Permissions);

            return Json(result);
        }
    }
}