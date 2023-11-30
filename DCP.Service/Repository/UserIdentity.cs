using DCP.Service.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DCP.Service.Repository
{
    public class UserIdentity : IUserIdentity
    {
        public string UserName { get { return HttpContext.Current.User.Identity.Name; } }

        public string Role { get {
                var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
                IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
                string role = claims.Where(x => x.Type == ClaimTypes.Role).FirstOrDefault().Value;
                return role;
            } }

        public int GetUserId()
        {
            var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
            IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
            string Id = claims.Where(x => x.Type == ClaimTypes.Sid).FirstOrDefault().Value;
            return Convert.ToInt32(Id);
        }

        public string GetUserType()
        {
            var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
            IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
            string UID = claims.Where(x => x.Type == "UserType").FirstOrDefault().Value;
            return UID;
        }

        public string GetRole()
        {
            var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
            IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
            string UID = string.Join(",",claims.Where(x => x.Type == ClaimTypes.Role).Select(x=>x.Value).ToList());
            return UID;
        }

        //public string UpdateClaimRole(string newRole)
        //{
        //    var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
        //    IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
        //    identity.RemoveClaim(identity.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role));
        //    identity.AddClaim(new Claim(ClaimTypes.Role, newRole));
            
        //    return "Success";
        //}

        public string GetEmail()
        {
            var identity = (System.Security.Claims.ClaimsIdentity)HttpContext.Current.User.Identity;
            IEnumerable<System.Security.Claims.Claim> claims = identity.Claims;
            string UID = claims.Where(x => x.Type == ClaimTypes.Email).FirstOrDefault().Value;
            return UID;
        }
    }
}
