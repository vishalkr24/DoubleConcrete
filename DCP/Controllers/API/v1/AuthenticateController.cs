using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.Models;
using DCP.Security;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;

namespace DCP.Controllers.API.v1
{
    [AllowAnonymous]
    public class AuthenticateController : ApiController
    {
        private readonly IAuthService authService;

        public AuthenticateController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost]
        public async Task<LoginResponse> UserEmailLogin(Authenticate model)
        {

            var result = await authService.userEmaillogin(model.Email, model.Password);
            if (result.Status)
            {
                var access_token = TokenManager.GenerateToken(result.Data);
                return new LoginResponse() { Status = true, Message = result.Message, Data = result.Data, access_token = access_token, expires_in = AppSettings.token_expire_time };
            }
            return new LoginResponse() { Status = false, Message = result.Message };
        }

        [HttpPost]
        public async Task<LoginResponse> UserPhoneLogin(PhoneAuthenticateModel model)
        {
            var result = await authService.userPhonelogin(model.Phone, model.Password);
            if (result.Status)
            {
                var access_token = TokenManager.GenerateToken(result.Data);
                return new LoginResponse() { Status = true, Message = result.Message, Data = result.Data, access_token = access_token, expires_in = AppSettings.token_expire_time };
            }
            return new LoginResponse() { Status = false, Message = result.Message };
        }

        [HttpPost]
        public async Task<LoginResponse> ExternalEmailLogin(ExternalEmailLogiViewModel model)
        {
            var result = await authService.LoginWithExternalEmail(model.Email);
            if (result.Status)
            {
                var access_token = TokenManager.GenerateToken(result.Data);
                return new LoginResponse() { Status = true, Message = result.Message, Data = result.Data, access_token = access_token, expires_in = AppSettings.token_expire_time };
            }
            return new LoginResponse() { Status = false, Message = result.Message };
        }

        [HttpPost]
        public async Task<LoginResponse> GuestUserToken(GuestUserViewModel model)
        {
            var result = await authService.GetUser(model.UserName, FormRole.GuestUser);
            if (result.Status)
            {
                var access_token = TokenManager.GenerateToken(result.Data);
                return new LoginResponse() { Status = true, Message = result.Message, Data = result.Data, access_token = access_token, expires_in = AppSettings.token_expire_time };
            }
            return new LoginResponse() { Status = false, Message = result.Message };
        }


        [JwtAuthentication]
        [HttpGet]
        public async Task<AddUpdateDelete> GetUserByEmail(string email)
        {
            return await authService.GetUserByEmail(email);
        }

        [JwtAuthentication]
        [HttpGet]
        public async Task<AddUpdateDelete> GetUser(string userName)
        {
            return await authService.GetUser(userName);
        }

        //[HttpPost]
        //public async Task<AddUpdateDelete> ForgotPassword(ForgotPasswordViewModel model)
        //{
        //    return await authService.forgotPassword(model.Email);
        //}

    }
}

