using AutoMapper;
using DCP.Service.IRepository;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DCP.DTO.Common;
using System.Data;
using DCP.DTO.AuthViewModel;
using DCP.Utility.Common;
using FormGeneratorDTOs.DTOs;
using System.Net.Http.Headers;
using AutoMapper.Configuration.Annotations;
using System.Web.Mvc;

namespace DCP.Service.Repository
{
    public class AuthService : IAuthService
    {
        private readonly IMapper mapper;
        private readonly ISqlFunction sqlFunction;
        private readonly IFormAPIRepository formAPIRepository;
        private readonly IUserIdentity userIdentity;
        private readonly RestClient _client;
        private readonly string _url = ConfigurationManager.AppSettings["webapibaseurl"];

        public AuthService(IMapper mapper, ISqlFunction sqlFunction, IFormAPIRepository formAPIRepository, IUserIdentity userIdentity)
        {
            this.mapper = mapper;
            this.sqlFunction = sqlFunction;
            this.formAPIRepository = formAPIRepository;
            this.userIdentity = userIdentity;
            _client = new RestClient(_url);
        }


        public async Task<AddUpdateDelete<IDictionary<string, object>>> GetUser(string email, string password, bool isToken = false)
        {
            try
            {
                string sqlQuery = $@" select u.*,STUFF((SELECT ',' + R.Role_Name FROM RoleMaster_1940 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
                                        FROM dbo.SplitString(u.Role_Id, ',')) FOR XML PATH('') ) ,1,1,'') as Role_Name  from UsersMaster_1938 u where u.User_Name='{email}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    var user = result.FirstOrDefault();

                    var pass = Aes256CbcEncrypter.Encrypt(password.ToString());
                    if (string.IsNullOrEmpty(user["Password_Hash"]?.ToString()) || Aes256CbcEncrypter.Decrypt(user["Password_Hash"].ToString()) != password)
                    {
                        return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = "Invalid Email or Password" };
                    }

                    if (user["Status"].ToString() == "true" || user["Status"].ToString() == "Active")
                    {
                        if (string.IsNullOrEmpty(user["Role_Id"]?.ToString()))
                        {
                            return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = "Access denied!!" };
                        }
                        if (isToken)
                        {
                            return new AddUpdateDelete<IDictionary<string, object>>() { Status = true, Message = "Success", Data = user };
                        }
                        //if (user["Role_Name"].ToString().ToUpper() == "ADMIN")
                        //{
                        //    return new AddUpdateDelete<IDictionary<string, object>>() { Status = true, Message = "Success", Data = user };
                        //}
                        if (!string.IsNullOrEmpty(user["Role_Name"].ToString()))
                        {
                            return new AddUpdateDelete<IDictionary<string, object>>() { Status = true, Message = "Success", Data = user };
                        }
                        else
                        {
                            return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = "Access denied!!" };
                        }
                    }
                    else
                    {
                        return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = "Account is deactive, please contact support team." };
                    }

                }
                else
                {
                    return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = "Invalid Email or Password" };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = ex.Message };
            }

        }


        public async Task<AddUpdateDelete> userEmaillogin(string email, string password)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],[USER_PASSWORD],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_EMAIL]='{email}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {

                    var user = result.FirstOrDefault();
                    if (string.IsNullOrEmpty(user["USER_PASSWORD"]?.ToString()) || Aes256CbcEncrypter.Decrypt(user["USER_PASSWORD"].ToString()) != password)
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Invalid Email or Password" };
                    }


                    if (!(user["IS_EMAIL_VERIFIED"]?.ToString() == "YES"))
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Email not verified, please contact support team." };
                    }

                    if (user["IS_ACTIVE"]?.ToString() == "YES")
                    {
                        if (string.IsNullOrEmpty(user["ROLE_NAME"]?.ToString()))
                        {
                            return new AddUpdateDelete() { Status = false, Message = "Access denied!!" };
                        }
                        string role = user["ROLE_NAME"].ToString();
                        string username = user["USER_NAME"].ToString();

                        return await GetUserByRole(username, role);
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Account is deactive, please contact support team." };
                    }

                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Invalid Email or Password" };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }


        public async Task<AddUpdateDelete> userPhonelogin(string phone, string password)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],[USER_PASSWORD],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_PHONE]='{phone}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    var user = result.FirstOrDefault();

                    if (string.IsNullOrEmpty(user["USER_PASSWORD"]?.ToString()) || Aes256CbcEncrypter.Decrypt(user["USER_PASSWORD"].ToString()) != password)
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Invalid Phone or Password" };
                    }

                    if (!(user["IS_PHONE_VERIFIED"]?.ToString() == "YES"))
                    {
                        return new AddUpdateDelete() { Status = false, Message = "PHONE not verified, please contact support team." };
                    }

                    if (user["IS_ACTIVE"]?.ToString() == "YES")
                    {
                        if (string.IsNullOrEmpty(user["ROLE_NAME"]?.ToString()))
                        {
                            return new AddUpdateDelete() { Status = false, Message = "Access denied!!" };
                        }
                        string role = user["ROLE_NAME"].ToString();
                        string username = user["USER_NAME"].ToString();

                        return await GetUserByRole(username, role);
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Account is deactive, please contact support team." };
                    }

                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Invalid Phone or Password" };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }


        public async Task<AddUpdateDelete> LoginWithExternalEmail(string email)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_EMAIL]='{email}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    var user = result.FirstOrDefault();
                    if (user["IS_ACTIVE"]?.ToString() == "YES")
                    {
                        if (string.IsNullOrEmpty(user["ROLE_NAME"]?.ToString()))
                        {
                            return new AddUpdateDelete() { Status = false, Message = "Access denied!!" };
                        }
                        string role = user["ROLE_NAME"].ToString();
                        string username = user["USER_NAME"].ToString();
                        return await GetUserByRole(username, role);
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = "Account is deactive, please contact support team." };
                    }

                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Invalid Email or Password" };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }


        public async Task<AddUpdateDelete> GetUser(string userName)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_NAME]=N'{userName}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    var user = result.FirstOrDefault();
                    string role = user["ROLE_NAME"].ToString();
                    string username = user["USER_NAME"].ToString();
                    var userResult = await GetUserByRole(username, role);
                    if (!userResult.Status)
                        return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                    else
                        return userResult;
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetUser(string userName, FormRole formRole)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_NAME]=N'{userName}' and user_m.[USER_ROLE]='{(int)formRole}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    var user = result.FirstOrDefault();
                    string role = user["ROLE_NAME"].ToString();
                    string username = user["USER_NAME"].ToString();
                    var userResult = await GetUserByRole(username, role);
                    if (!userResult.Status)
                        return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                    else
                        return userResult;
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }

        public async Task<AddUpdateDelete> GetUserByEmail(string email)
        {
            try
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_EMAIL]=N'{email}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    var user = result.FirstOrDefault();


                    string role = user["ROLE_NAME"].ToString();
                    string username = user["USER_NAME"].ToString();
                    var userResult = await GetUserByRole(username, role);
                    if (!userResult.Status)
                        return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                    else
                        return userResult;
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }
        }


        public async Task<AddUpdateDelete> UserVerificatiom(string token, string userName)
        {
            try
            {
                string sqlString = $@" update [USER_TOKEN_1950] set VERIFICATION_TIME='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}',[IS_ACTIVE]='NO',updated_at=getdate()  where [TOKEN]='{token}' and [USER_NAME]=N'{userName}'";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                if (result > 0)
                {
                    sqlString = $@" update USER_MASTER_1921 set IS_ACTIVE='YES',IS_EMAIL_VERIFIED='YES' where [USER_NAME]=N'{userName}'";
                    result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (result > 0)
                    {

                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }

        }

        public async Task<AddUpdateDelete> ResetPassword(string token, string userName, string newPassword)
        {
            try
            {
                string sqlString = $@" update [USER_TOKEN_1950] set VERIFICATION_TIME='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}',[IS_ACTIVE]='NO',updated_at=getdate()  where [TOKEN]='{token}'";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                if (result > 0)
                {
                    sqlString = $@" update USER_MASTER_1921 set USER_PASSWORD='{newPassword}' where [USER_NAME]=N'{userName}'";
                    result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                    if (result > 0)
                    {

                        return new AddUpdateDelete() { Status = true, Message = AppMessage.Success };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                    }
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = AppMessage.SomeInternalError };
            }

        }

        public async Task<AddUpdateDelete> GetToken(string token, string userName)
        {

            string sqlString = $@" select *from [dbo].[USER_TOKEN_1950] where [TOKEN]='{token}' and [USER_NAME]='{userName}' order by created_at desc";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);

            if (result.Count() > 0)
            {
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result.FirstOrDefault() };
            }
            else
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
            }
        }
        public async Task<AddUpdateDelete> GetToken(string token)
        {

            string sqlString = $@" select *from [dbo].[USER_TOKEN_1950] where [TOKEN]='{token}' order by created_at desc";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);

            if (result.Count() > 0)
            {
                return new AddUpdateDelete() { Status = true, Message = AppMessage.Success, Data = result.FirstOrDefault() };
            }
            else
            {
                return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
            }
        }

        //public async Task<AddUpdateDelete> forgotPassword(string email)
        //{

        //    var userResult = await GetUserByEmail(email);
        //    if (userResult.Status)
        //    {
        //        var user = userResult.Data as IDictionary<string, object>;
        //        var result = await resetpasswordLink(user["USER_NAME"].ToString(), email);
        //        return result;
        //    }
        //    else
        //    {
        //        return new AddUpdateDelete() { Status = false, Message = AppMessage.NotFound };
        //    }
        //}

        private async Task<AddUpdateDelete> GetUserByRole(string userName, string role)
        {
            if (role == "MOODIES_USER")
            {
                string sqlQuery = $@"SELECT moodies_user.*,user_m.[USER_NAME],user_m.[USER_EMAIL],user_m.[USER_PHONE],user_m.[USER_UID],user_m.[USER_SOURCE],user_m.[IS_ACTIVE],user_m.[IS_EMAIL_VERIFIED], user_m.[IS_PHONE_VERIFIED],user_m.[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                              FROM [dbo].[MOODIES_USER_1923] moodies_user 
                              join USER_MASTER_1921 user_m  on user_m.[USER_NAME]=moodies_user.[M_USER_NAME] 
                              join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                              where moodies_user.[M_USER_NAME]=N'{userName}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = "Success", Data = result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Invalid Email or Password" };
                }
            }

            if (role == "COUNSELLOR")
            {
                string sqlQuery = $@"  SELECT cllr.*,user_m.[USER_NAME],user_m.[USER_EMAIL],user_m.[USER_PHONE],user_m.[USER_UID],user_m.[USER_SOURCE],user_m.[IS_ACTIVE],user_m.[IS_EMAIL_VERIFIED], user_m.[IS_PHONE_VERIFIED],user_m.[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                              FROM [dbo].[COUNSELLOR_1925] cllr
                              join USER_MASTER_1921 user_m  on user_m.[USER_NAME]=cllr.[CLLR_USER_NAME] 
                              join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                              where cllr.[CLLR_USER_NAME] =N'{userName}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = "Success", Data = result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Invalid Email or Password" };
                }
            }
            if (role == "GUEST")
            {
                string sqlQuery = $@"select user_m.Id,user_m.formId,user_m.formGroupKey,user_m.[created_at],user_m.[updated_at],user_m.[created_by],user_m.[updated_by],[USER_NAME],                [USER_EMAIL],[USER_PHONE],[USER_UID],[USER_SOURCE],[IS_ACTIVE],[IS_EMAIL_VERIFIED],
                                [IS_PHONE_VERIFIED],[USER_ROLE],user_role.[ROLE_NAME],[PROFILE_STATUS]
                                from USER_MASTER_1921 user_m 
                                left join [dbo].[USER_ROLE_1924] user_role on user_role.Id=user_m.[USER_ROLE]
                                where [USER_NAME]=N'{userName}'";
                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);

                if (result.Count() > 0)
                {
                    return new AddUpdateDelete() { Status = true, Message = "Success", Data = result.FirstOrDefault() };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "Invalid Email or Password" };
                }
            }

            return new AddUpdateDelete() { Status = false, Message = "Access denied!!" };
        }
        //private async Task<AddUpdateDelete> sendActivationLink(string UserName, string Email, FormRole Role)
        //{
        //    var userToken = new UserToken()
        //    {
        //        USER_EMAIL = Email,
        //        USER_NAME = UserName,
        //        TOKEN = Guid.NewGuid().ToString(),
        //        TOKEN_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
        //        IS_ACTIVE = "YES"
        //    };
        //    var userTokeDic = userToken.ToDictionary();

        //    Form_DataTable request = new Form_DataTable();
        //    request.formId = (int)FormSetting.USER_TOKEN_FORM;
        //    request.action = (int)FormAction.Save;
        //    request.formGroupKey = Guid.NewGuid().ToString();
        //    request.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(userTokeDic);

        //    var result = (await formAPIRepository.GeneratedFormData(request)).Data;

        //    if (result.res == 1)
        //    {
        //        var result2 = SendActivationLink.sendlink(userToken, Role);
        //        if (result2.Status)
        //        {
        //            return new AddUpdateDelete() { Status = true, Message = "User Activation Link send!" };
        //        }
        //        return new AddUpdateDelete() { Status = false, Message = result2.Message };
        //    }
        //    return new AddUpdateDelete() { Status = false, Message = "User Activation Link not generate!" };
        //}

        //private async Task<AddUpdateDelete> resetpasswordLink(string UserName, string Email)
        //{
        //    var userToken = new UserToken()
        //    {
        //        USER_EMAIL = Email,
        //        USER_NAME = UserName,
        //        TOKEN = Guid.NewGuid().ToString(),
        //        TOKEN_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
        //        IS_ACTIVE = "YES"
        //    };
        //    var userTokeDic = userToken.ToDictionary();

        //    Form_DataTable request = new Form_DataTable();
        //    request.formId = (int)FormSetting.USER_TOKEN_FORM;
        //    request.action = (int)FormAction.Save;
        //    request.formGroupKey = Guid.NewGuid().ToString();
        //    request.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(userTokeDic);

        //    var result = (await formAPIRepository.GeneratedFormData(request)).Data;

        //    if (result.res == 1)
        //    {
        //        var result2 = SendActivationLink.sendlinkForResetPassword(userToken);
        //        if (result2.Status)
        //        {
        //            return new AddUpdateDelete() { Status = true, Message = "Password reset Link send!" };
        //        }
        //        return new AddUpdateDelete() { Status = false, Message = result2.Message };
        //    }
        //    return new AddUpdateDelete() { Status = false, Message = "Password Link not generate!" };
        //}


        public async Task<AddUpdateDelete> CheckUserExists(string UserName)
        {
            try
            {
                string sqlQuery = $@"select UserName,Status from UsersMaster_1938 where UserName='{UserName}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {

                    var user = result.FirstOrDefault();

                    if (user["Status"]?.ToString() == "0")
                    {
                        return new AddUpdateDelete() { Status = false, Message = "your account deactivated Please contact to administrator!" };
                    }
                    else
                    {
                        return new AddUpdateDelete() { Status = true, Message = "" };
                    }

                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "No account found !" };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }

        public async Task<AddUpdateDelete> GetCommonUserDetailsbyUserName(string UserName)
        {
            try
            {
                string sqlQuery = $@"select u.Id,u.UserName,u.FirstName,u.LastName,u.EmailId,u.PasswordHash,u.MobileNo,u.Status,u.RoleId,R.RoleName from  UsersMaster_1938  u inner join RoleMaster_1940 R on  u.RoleId=R.Id where u.UserName='{UserName}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {

                    var user = result.FirstOrDefault();
                    return new AddUpdateDelete() { Status = false, Message = "success !", Data = user };
                }
                else
                {
                    return new AddUpdateDelete() { Status = false, Message = "No account found !" };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete() { Status = false, Message = ex.Message };
            }

        }


    }
}
