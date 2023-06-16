using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace DCPWeb.Security
{
    public static class LoginUser
    {
        public static string UserName { get { return HttpContext.Current.User.Identity.Name; } }

        public static string Role
        {
            get
            {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
                string role = claims.Where(x => x.Type == ClaimTypes.Role).FirstOrDefault().Value;
                return role;
            }
        }
        public static string Email
        {
            get
            {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
                string email = claims.Where(x => x.Type == ClaimTypes.Email).FirstOrDefault().Value;
                return email;
            }
        }
        public static string ProfilePic
        {
            get
            {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
                string pic = claims.Where(x => x.Type == "PROFILE_PIC").FirstOrDefault()?.Value ?? AppSettings.default_image;
                return pic;
            }
        }
        public static int Id
        {
            get
            {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
                int id = Convert.ToInt32(claims.Where(x => x.Type == ClaimTypes.Sid).FirstOrDefault()?.Value ?? "0");
                return id;
            }
        }
        public static string formGroupKey
        {
            get
            {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
                string formgroupkey = claims.Where(x => x.Type == "formGroupKey").FirstOrDefault()?.Value ?? "";
                return formgroupkey;
            }
        }
    }
}