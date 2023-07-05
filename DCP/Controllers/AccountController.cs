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

namespace DCP.Controllers
{
    public class AccountController : Controller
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
                    return Redirect("/#/Home");
                }
                if (user["Role_Name"].ToString() == "Gas station")
                {
                    return Redirect("/#/Home");
                }

                if (user["Role_Name"].ToString() == "Maintenance shop")
                {
                    return Redirect("/#/Home");
                }

                if (user["Role_Name"].ToString() == "Operator")
                {
                    return Redirect("/#/OperatorDasboard");
                }

                if (user["Role_Name"].ToString() == "Part-time")
                {
                    return Redirect("/#/Home");
                }

                if (user["Role_Name"].ToString() == "Sales person/ Logistic department (ticket creator)")
                {
                    return Redirect("/#/Home");
                }

                if (user["Role_Name"].ToString() == "Trailer driver")
                {
                    return Redirect("/#/Home");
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

        [HttpGet]
        public async Task<ActionResult> verification(string userName, string token, string role)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["failed"] = "Invalid Request";
                return View();
            }
            var result = await authService.GetToken(token, userName);
            if (result.Status && (result.Data as IDictionary<string, object>)["IS_ACTIVE"]?.ToString() == "YES")
            {
                var tokeData = result.Data as IDictionary<string, object>;
                var _createdTime = tokeData["TOKEN_TIME"]?.ToString();
                DateTime createdTime;
                if (DateTime.TryParse(_createdTime, out createdTime))
                {

                    if (DateTime.Now.Subtract(createdTime).TotalHours > 24)
                    {
                        TempData["failed"] = "Email Activation Link Expired!";
                        return View();
                    }
                    var verificationResult = await authService.UserVerificatiom(token, userName);
                    if (verificationResult.Status)
                    {
                        TempData["success"] = "Email verification successfully. you can login your account on mobile app.";
                        return View();
                    }
                    else
                    {
                        TempData["failed"] = verificationResult.Message;
                        return View();
                    }
                }
                else
                {
                    TempData["failed"] = "Invalid Token";
                    return View();
                }
            }
            else
            {
                TempData["failed"] = "Invalid activation link!";
                return View();
            }
        }

        [HttpGet]
        public async Task<ActionResult> resetpassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["failed"] = "Invalid Request";
                return View();
            }
            var result = await authService.GetToken(token);
            if (result.Status && (result.Data as IDictionary<string, object>)["IS_ACTIVE"]?.ToString() == "YES")
            {
                var tokeData = result.Data as IDictionary<string, object>;
                var _createdTime = tokeData["TOKEN_TIME"]?.ToString();
                DateTime createdTime;
                if (DateTime.TryParse(_createdTime, out createdTime))
                {

                    if (DateTime.Now.Subtract(createdTime).TotalHours > 24)
                    {
                        TempData["failed"] = "Reset Password Link Expired!";
                        return View();
                    }
                    TempData["success"] = "reset password link verified please reset your password!";
                    ResetPasswordViewModel model = new ResetPasswordViewModel() { token = token };
                    return View(model);
                }
                else
                {
                    TempData["failed"] = "Invalid Token!";
                    return View();
                }
            }
            else
            {
                TempData["failed"] = "Invalid activation link!";
                return View();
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
            if (result.Status && (result.Data as IDictionary<string, object>)["IS_ACTIVE"]?.ToString() == "YES")
            {
                var tokeData = result.Data as IDictionary<string, object>;
                var _createdTime = tokeData["TOKEN_TIME"]?.ToString();
                DateTime createdTime;
                if (DateTime.TryParse(_createdTime, out createdTime))
                {

                    if (DateTime.Now.Subtract(createdTime).TotalHours > 24)
                    {
                        ModelState.AddModelError("", "Reset Password Link Expired!");
                        return View();
                    }
                    model.newpassword = Aes256CbcEncrypter.Encrypt(model.newpassword);
                    result = await authService.ResetPassword(model.token, tokeData["USER_NAME"].ToString(), model.newpassword);
                    if (result.Status)
                    {
                        ModelState.Clear();
                        TempData["success"] = "password reset successfully. you can login your account on mobile app.";
                    }
                    else
                    {
                        ModelState.Clear();
                        ModelState.AddModelError("", result.Message);
                    }
                    return View();
                }
                else
                {
                    ModelState.Clear();
                    ModelState.AddModelError("", "Invalid activation link!");
                    return View();
                }
            }
            else
            {
                ModelState.Clear();
                ModelState.AddModelError("", "Invalid activation link!");
                return View();
            }
        }
    }
}