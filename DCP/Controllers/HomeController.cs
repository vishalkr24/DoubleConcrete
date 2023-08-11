using DocumentFormat.OpenXml.EMMA;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security;
using DCP.Security;
using DCP.Service.Repository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using DCP.Service.IRepository;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using System.Threading.Tasks;

namespace DCP.Controllers
{
    //[MyAuthorize(Roles = "ADMIN")]
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IAdminService adminService;
        

        public HomeController(IAdminService adminService)
        {
            this.adminService = adminService;
        }
        public async Task<ActionResult> Index()
        {
            var loginresult = await adminService.GetUser(User.Identity.Name);

            if (loginresult.Status)
            {
                var loguser = loginresult.Data as IDictionary<string,object>;

                var userPic = !string.IsNullOrEmpty(loguser["Profile_picture"]?.ToString()) ? loguser["Profile_picture"]?.ToString() : AppSettings.default_image;

                User.AddUpdateClaim("Profile_picture", userPic);
                return View();
            }
            else
            {
                Session.Clear();
                Session.RemoveAll();
                Session.Abandon();
                TempData.Clear();
                if (HttpContext != null)
                {
                    HttpContext.Request.Cookies.Clear();
                }

                HttpContext.GetOwinContext().Authentication.SignOut();
                return RedirectToAction("Login", "Account");
            }
        }

        public async Task<ActionResult> EditIndex()
        {
            var loginresult = await adminService.GetUser(User.Identity.Name);

            if (loginresult.Status)
            {
                var loguser = loginresult.Data as IDictionary<string, object>;

                var userPic = !string.IsNullOrEmpty(loguser["Profile_picture"]?.ToString()) ? loguser["Profile_picture"]?.ToString() : AppSettings.default_image;

                User.AddUpdateClaim("Profile_picture", userPic);
                return View();
            }
            else
            {
                Session.Clear();
                Session.RemoveAll();
                Session.Abandon();
                TempData.Clear();
                if (HttpContext != null)
                {
                    HttpContext.Request.Cookies.Clear();
                }

                HttpContext.GetOwinContext().Authentication.SignOut();
                return RedirectToAction("Login", "Account");
            }
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}