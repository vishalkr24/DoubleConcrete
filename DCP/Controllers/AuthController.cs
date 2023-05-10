using DCP.Common;
using DCP.Helper;
using DCP.Repository.UserMaster.Queries;
using DCP.Repository;
using DCP.ViewModel.Authenticate.Request;
using DCP.ViewModel.UserMaster;
using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class AuthController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserMasterQueries _userMasterQueries;
        private readonly IUserTokensQueries _userTokensQueries;
        private readonly IUnitOfWorkEntityFramework _unitOfWorkEntityFramework;

        public AuthController(ILogger<HomeController> logger, IUserMasterQueries _userMasterQueries, IUserTokensQueries _userTokensQueries, IUnitOfWorkEntityFramework _unitOfWorkEntityFramework)
        {
            _logger = logger;
            this._userMasterQueries = _userMasterQueries;
            this._userTokensQueries = _userTokensQueries;
            this._unitOfWorkEntityFramework = _unitOfWorkEntityFramework;
        }

       
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Authenticate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Authenticate(AuthenticateRequest loginViewModel)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    if (!_userMasterQueries.CheckUserExists(loginViewModel.Username))
                    {
                        ModelState.AddModelError("", "Entered Username or Password is Invalid");
                    }
                    else
                    {
                        var loggedInuserdetails = _userMasterQueries.GetCommonUserDetailsbyUserName(loginViewModel.Username);

                        if (loggedInuserdetails == null)
                        {
                            ModelState.AddModelError("", "Entered Username or Password is Invalid");
                            return View();
                        }

                        var usersalt = _userTokensQueries.GetUserSaltbyUserid(loggedInuserdetails.Id);
                        if (usersalt == null)
                        {
                            ModelState.AddModelError("", "Entered Username or Password is Invalid");
                            return View();
                        }



                        if (loggedInuserdetails.Status == false)
                        {
                            ModelState.AddModelError("", "Your Account is InActive Contact Administrator");
                            return View();
                        }

                        var generatedhash = HashHelper.CreateHashSHA512(loginViewModel.Password, usersalt.PasswordSalt);

                        if (string.Equals(loggedInuserdetails.PasswordHash, generatedhash, StringComparison.Ordinal))
                        {
                            SetAuthenticationCookie();
                            SetApplicationSession(loggedInuserdetails);

                            switch (loggedInuserdetails.RoleId)
                            {
                                case 1:

                                    return RedirectToAction("Home", "Home");
                                case 2:
                                    return RedirectToAction("Home", " Home");
                            }

                        }
                        else
                        {
                            ModelState.AddModelError("", "Entered Id or Password is Invalid");
                        }

                        return View();
                    }
                }

                return View();
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        private void SetAuthenticationCookie()
        {
            string strAuthToken = Guid.NewGuid().ToString();
            HttpContext.Session.SetString(AllSessionKeys.AuthenticationToken, strAuthToken);
            Response.Cookies.Append(AllSessionKeys.AuthenticationToken, strAuthToken);
        }

        private void SetApplicationSession(CommonUserDetailsViewModel commonUser)
        {
            HttpContext.Session.SetInt32(AllSessionKeys.RoleId, commonUser.RoleId);
            HttpContext.Session.SetString(AllSessionKeys.UserId, Convert.ToString(commonUser.Id));
            HttpContext.Session.SetString(AllSessionKeys.UserName, Convert.ToString(commonUser.UserName));
            HttpContext.Session.SetString(AllSessionKeys.RoleName, Convert.ToString(commonUser.RoleName));
            if (commonUser.FirstName != null)
                HttpContext.Session.SetString(AllSessionKeys.FirstName, Convert.ToString(commonUser.FirstName));

            HttpContext.Session.SetString(AllSessionKeys.EmailId, Convert.ToString(commonUser.EmailId));
            HttpContext.Session.SetString(AllSessionKeys.MobileNo, Convert.ToString(commonUser.MobileNo));
        }


        [HttpPost]
        public IActionResult Logout()
        {
            try
            {
                CookieOptions option = new CookieOptions();

                if (Request.Cookies[AllSessionKeys.AuthenticationToken] != null)
                {
                    option.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Append(AllSessionKeys.AuthenticationToken, "", option);
                }

                HttpContext.Session.Clear();
                return RedirectToAction("Authenticate", "Home");
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
