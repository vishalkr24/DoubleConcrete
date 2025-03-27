using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DCP.Utility.Common
{
    public class SendActivationLink
    {
        public static AddUpdateDelete sendlinkForResetPassword(UserToken userToken, IDictionary<string, object> userDetails)
        {
            try
            {
                StringBuilder strBody = new StringBuilder();
                Dictionary<string, object> LookUpDict = new Dictionary<string, object>();
                var urlBuilder =
                    new UriBuilder(HttpContext.Current.Request.Url.AbsoluteUri)
                    {
                        Path = HttpContext.Current.Request.ApplicationPath,
                        Query = null,
                        Fragment = null
                    };
                string url = urlBuilder.ToString();
                var baseUrl = string.Format("{0}://{1}/{2}", HttpContext.Current.Request.Url.Scheme, HttpContext.Current.Request.Url.Authority, $"/");
                string resetlink = baseUrl + $"Account/resetpassword?token={userToken.TOKEN}";
                //var logourl = string.Format("{0}://{1}/{2}", HttpContext.Current.Request.Url.Scheme, HttpContext.Current.Request.Url.Authority, $"/otaContent/assets/img/favicon.png");
                string contactlink = "";
                string contact = "";
                string fax = "";
                string appemail = "";
                string emailTemplate = "";

                using (StreamReader sr = new StreamReader(HttpContext.Current.Server.MapPath("~/EmailTemplates/ResetPasswordTemplate.html")))
                {
                    emailTemplate = sr.ReadToEnd();
                }

                strBody.Append(emailTemplate);

                
                strBody.Replace("<%USER_ID%>", userDetails["User_Name"]?.ToString() ?? "");
                strBody.Replace("<%RESET_LINK%>", resetlink);
                strBody.Replace("<%BASE_URL%>", baseUrl);

                Dictionary<string, object> dictMail = new Dictionary<string, object>();
                dictMail.Add("ToEmail", userToken.USER_EMAIL);
                dictMail.Add("Subject", "Reset Password");
                dictMail.Add("Body", strBody);
                //var result = EmailNotification.SendEmail(dictMail);
                var result = EmailNotification.SendEmailAsync(userToken.USER_EMAIL, strBody.ToString(), "Forgot Password");
                //logger.Info(resetlink);
                if (result)
                {
                    return new AddUpdateDelete() { Status = true };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Email send Failed" };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }
    }
}
