using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using DCP.Models;
using DCP.Service.IRepository;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using DCP.Utility.Common;
using DocumentFormat.OpenXml.Bibliography;
using DCP.Service.Repository;
using DCP.Security;
using DCP.DTO.AuthViewModel;
using DCP.Utility.Resources;

namespace DCP.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IAuthService authService;
        private readonly IAdminService adminService;

        public AccountController(IAuthService authService, IAdminService adminService)
        {
            this.authService = authService;
            this.adminService = adminService;
        }
        // GET: Account
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> ForgotPassword()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            var userData = await authService.GetUser(model.User_Name);

            if (userData.Status)
            {
                if (User.Identity.IsAuthenticated)
                {
                    if (string.IsNullOrEmpty(userData.Data["Email_Id"]?.ToString()))
                    {
                        ViewBag.ErrorMessage = "Email Id not registered to send link.";
                        return View(model);
                    }
                }

                var linkResult = await authService.SendresetpasswordLink(model.User_Name, userData.Data["Email_Id"]?.ToString());//USER_EMAILUSER_ID

                if (linkResult.Status)
                {
                    ViewBag.SuccessMessage = $"Reset password link has been sent to your registered email Id.";
                    ModelState.Clear();
                    return View();
                }
                else
                {
                    ViewBag.ErrorMessage = linkResult.Message;
                }
            }
            else
            {
                ViewBag.ErrorMessage = "Enter a valid user id";
            }

            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> resetpassword(string token)
        {


            ResetPasswordViewModel model = new ResetPasswordViewModel() { token = token };
            if (string.IsNullOrEmpty(token))
            {
                TempData["failed"] = "Invalid Request"; //"Invalid Request";
                //return View(model);
                return RedirectToAction("InvalidUrl");
            }
            var result = await authService.GetToken(token);

            if (result.Status == true)
            {
                if (result.Data["IS_ACTIVE"] != "YES")
                {
                    TempData["failed"] = "Invalid Request"; //"Invalid Request!";
                    return RedirectToAction("InvalidUrl");
                }

                if (result.Status && (result.Data as IDictionary<string, object>)["IS_ACTIVE"]?.ToString() == "YES")
                {
                    var tokeData = result.Data as IDictionary<string, object>;
                    var _createdTime = tokeData["TOKEN_TIME"]?.ToString();
                    DateTime createdTime;
                    if (DateTime.TryParse(_createdTime, out createdTime))
                    {
                        if (DateTime.Now.Subtract(createdTime).TotalHours > 24)
                        {
                            TempData["failed"] = "Invalid Request";
                            return RedirectToAction("InvalidUrl");
                        }

                        return View(model);
                    }
                    else
                    {
                        TempData["failed"] = "Invalid Request";
                        return RedirectToAction("InvalidUrl");
                    }
                }
                else
                {
                    TempData["failed"] = "Invalid Request";
                    return RedirectToAction("InvalidUrl");
                }
            }
            else
            {
                TempData["failed"] = "Invalid Request";
                return RedirectToAction("InvalidUrl");
            }


        }

        [HttpPost]
        public async Task<ActionResult> resetpassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await authService.GetToken(model.token);
            if (result.Data["IS_ACTIVE"] != "YES")
            {
                TempData["failed"] = "Reset password link expired!";
            }

            if (result.Status && (result.Data as IDictionary<string, object>)["IS_ACTIVE"]?.ToString() == "YES")
            {
                var tokeData = result.Data as IDictionary<string, object>;
                var _createdTime = tokeData["TOKEN_TIME"]?.ToString();
                DateTime createdTime;
                if (DateTime.TryParse(_createdTime, out createdTime))
                {

                    if (DateTime.Now.Subtract(createdTime).TotalHours > 24)
                    {
                        TempData["failed"] = "Reset password link expired!";
                    }
                    result = await authService.ResetPassword(model.token, result.Data["USER_NAME"].ToString(), model.newpassword);
                    if (result.Status)
                    {
                        ModelState.Clear();
                        TempData["Resetsuccess"] = "Password updated successfully!";
                    }
                    else
                    {
                        ModelState.Clear();
                        ModelState.AddModelError("", result.Message);
                    }
                }
                else
                {
                    ModelState.Clear();
                    TempData["failed"] = "Invalid activation link!";
                }
            }
            else
            {
                ModelState.Clear();
                TempData["failed"] = "Invalid activation link!";
            }
            return View(model);
        }



        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(Authenticate model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var loginresult = await authService.GetUser(model.Email, model.Password);

            if (loginresult.Status)
            {
                var user = loginresult.Data;

                var userPic = !string.IsNullOrEmpty(user["Profile_picture"]?.ToString()) ? user["Profile_picture"]?.ToString() : AppSettings.default_image;
                var claims = new ClaimsIdentity(new[] {
                                                    new Claim(ClaimTypes.NameIdentifier,user["User_Name"].ToString()),
                                                    new Claim(ClaimTypes.Name,user["User_Name"].ToString()),
                                                    new Claim(ClaimTypes.Email, user["Email_Id"].ToString()),
                                                    new Claim(ClaimTypes.Sid, user["Id"].ToString()),
                                                    new Claim("PROFILE_PIC",userPic),
                                                    new Claim("English_Name",user["English_Name"].ToString()),
                                                    new Claim("Chinese_Name",user["Chinese_Name"].ToString()),
                                                    new Claim("UserType", "General"),
                                                    //new Claim("formGroupKey",user["formGroupKey"]?.ToString()??""),
                                                    }, CookieAuthenticationDefaults.AuthenticationType);


                foreach (var r in user["Role_Name"].ToString().Split(','))
                {
                    claims.AddClaim(new Claim(ClaimTypes.Role, r));
                }

                HttpContext.GetOwinContext().Authentication.SignIn(new AuthenticationProperties { IsPersistent = true }, claims);
                //return RedirectToAction("Index", "Home");

                if (user["Role_Name"].ToString() == "Admin")
                {
                    return Redirect("/#/Home");
                }

                if (user["Role_Name"].ToString() == "Customer")
                {
                    return Redirect("/#/Home");
                }

                if (user["Role_Name"].ToString() == "Delivery driver")
                {
                    return Redirect("/#/DeliveryDriverDasboard");
                }
                if (user["Role_Name"].ToString() == "Gas station")
                {
                    return Redirect("/#/GaisStationDasboard");
                }

                if (user["Role_Name"].ToString() == "Maintenance shop")
                {
                    return Redirect("/#/RepairShopDasboard");
                }

                if (user["Role_Name"].ToString() == "Operator")
                {
                    return Redirect("/#/OperatorDasboard");
                }

                if (user["Role_Name"].ToString() == "Part-time")
                {
                    return Redirect("/#/PartTimeDasboard");
                }

                if (user["Role_Name"].ToString().Contains("Sales person"))
                {
                    return Redirect("/#/Home");
                }

                if (user["Role_Name"].ToString() == "Trailer driver")
                {
                    return Redirect("/#/TraileryDriverDasboard");
                }
                else
                {
                    return Redirect("/#/Home");
                }

                //OperatorDasboard
            }
            else
            {
                ModelState.AddModelError("", loginresult.Message);
            }

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> SuperadminLogin()
        {
            UserIdentity user = new UserIdentity();
            if (User.Identity.IsAuthenticated)
            {
                if (user.GetUserType() == "Super")
                {
                    return RedirectToAction("Index", "Superadmin");
                }
            }

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SuperadminLogin(Authenticate model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            bool loginresult = false;

            if (model.Email == "Superadmin@augursinnovation.com" && model.Password == "123456")
            {
                loginresult = true;
            }

            if (loginresult)
            {
                var claims = new ClaimsIdentity(new[] {
                                                    new Claim(ClaimTypes.NameIdentifier,"Superadmin123456"),
                                                    new Claim(ClaimTypes.Name,"Superadmin123456"),
                                                    new Claim(ClaimTypes.Email, "Superadmin@augursinnovation.com"),
                                                    new Claim(ClaimTypes.Sid, "-1"),
                                                    new Claim("PROFILE_PIC", ""),
                                                    new Claim("English_Name", ""),
                                                    new Claim("Chinese_Name", ""),
                                                    new Claim("UserType", "Super"),
                                                    new Claim(ClaimTypes.Role, "Superadmin"),
                                                    //new Claim("formGroupKey",user["formGroupKey"]?.ToString()??""),
                                                    }, CookieAuthenticationDefaults.AuthenticationType);


                HttpContext.GetOwinContext().Authentication.SignIn(new AuthenticationProperties { IsPersistent = true }, claims);

                return Redirect("/Superadmin/Index#/");
            }
            else
            {
                ModelState.AddModelError("", "Invalid Credentials");
            }

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetCurrentRole()
        {
            if (User.Identity.IsAuthenticated)
            {
                UserIdentity user = new UserIdentity();
                return Json(user.GetRole(), JsonRequestBehavior.AllowGet);
            }
            return Json("No Role", JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public async Task<ActionResult> UpdateRoleClaim()
        {
            var userData = (await adminService.GetUser(User.Identity.Name)).Data as IDictionary<string, object>;

            var identity = (ClaimsIdentity)HttpContext.User.Identity;
            var CurrentUserRoles = identity.Claims.Where(x => x.Type == ClaimTypes.Role).Select(x => x.Value).ToList();
            var userRoles = userData["Role_Name"].ToString().Split(',');
            bool anychangeRole = false;

            foreach (var r in userRoles)
            {
                if (!CurrentUserRoles.Any(x => x == r))
                {
                    anychangeRole = true;
                }
            }

            if (userRoles.Length != CurrentUserRoles.Count())
            {
                anychangeRole = true;
            }

            if (anychangeRole && userData["User_Name"].ToString() == User.Identity.Name)
            {
                User.AddUpdateClaimRole(ClaimTypes.Role, userData["Role_Name"].ToString());
            }

            return Json(CurrentUserRoles, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult Logout()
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
            return RedirectToAction("Login");
        }

        public ActionResult AcessDenied()
        {

            return View();
        }
    }
}