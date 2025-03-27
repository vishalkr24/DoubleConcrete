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


        public async Task<AddUpdateDelete<IDictionary<string, object>>> GetUser(string userName, string password, bool isToken = false)
        {
            try
            {
                string sqlQuery = $@" select u.*,STUFF((SELECT ',' + R.Role_Name FROM RoleMaster_1940 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
                                        FROM dbo.SplitString(u.Role_Id, ',')) FOR XML PATH('') ) ,1,1,'') as Role_Name  from UsersMaster_1938 u where u.User_Name='{userName}'";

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

        public async Task<AddUpdateDelete<IDictionary<string, object>>> GetUser(string userName)
        {
            try
            {
                string sqlQuery = $@" select u.*,STUFF((SELECT ',' + R.Role_Name FROM RoleMaster_1940 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
                                        FROM dbo.SplitString(u.Role_Id, ',')) FOR XML PATH('') ) ,1,1,'') as Role_Name  from UsersMaster_1938 u where u.User_Name='{userName}'";

                var result = await sqlFunction.ExecuteSqlQuery(sqlQuery);
                if (result.Count() > 0)
                {
                    var user = result.FirstOrDefault();

                    if (user["Status"].ToString() == "true" || user["Status"].ToString() == "Active")
                    {
                        return new AddUpdateDelete<IDictionary<string, object>>() { Status = true, Message = "Success", Data = user };
                    }
                    else
                    {
                        return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = "Account is deactive, please contact support team." };
                    }

                }
                else
                {
                    return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = "Invalid Email" };
                }
            }
            catch (Exception ex)
            {

                return new AddUpdateDelete<IDictionary<string, object>>() { Status = false, Message = ex.Message };
            }

        }

        public async Task<AddUpdateDelete> SendresetpasswordLink(string UserName, string Email)
        {
            var userDetails = await GetUser(UserName);

            if (userDetails.Status)
            {
                var userToken = new UserToken()
                {
                    USER_EMAIL = Email,
                    USER_NAME = UserName,
                    TOKEN = Guid.NewGuid().ToString(),
                    TOKEN_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    IS_ACTIVE = "YES"
                };
                var userTokeDic = userToken.ToDictionary();

                Form_DataTable request = new Form_DataTable();
                request.action = (int)FormAction.Save;
                request.formId = (int)FormSetting.USER_TOKEN;
                request.formGroupKey = Guid.NewGuid().ToString();
                request.formfieldDataListTemp = CustomMethods.ConvertDicToNameValuePair(userTokeDic);

                var result = (await formAPIRepository.GeneratedFormData(request)).Data;

                if (result.res == 1)
                {
                    var result2 = SendActivationLink.sendlinkForResetPassword(userToken, userDetails.Data as IDictionary<string, object>);
                    if (result2.Status)
                    {
                        return new AddUpdateDelete() { Status = true, Message = "User Activation Link send!" };
                    }
                    return new AddUpdateDelete() { Status = false, Message = result2.Message };
                }
                return new AddUpdateDelete() { Status = false, Message = "User Activation Link not generate!" };
            }
            else
            {
                return new AddUpdateDelete() { Status = false, Message = "No user found" };
            }
        }

        public async Task<AddUpdateDelete> GetToken(string token)
        {
            string sqlString = $@" select * from [dbo].[UserToken_1986] where [TOKEN]='{token}' order by created_at desc";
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

        public async Task<AddUpdateDelete> ResetPassword(string token, string userName, string newPassword)
        {
            try
            {
                newPassword = Aes256CbcEncrypter.Encrypt(newPassword);

                string sqlString = $@" update [UserToken_1986] set VERIFICATION_TIME='{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}',[IS_ACTIVE]='NO',updated_at=getdate()  where [TOKEN]='{token}'";

                var result = await sqlFunction.ExecuteSqlCommandQuery(sqlString);
                if (result > 0)
                {
                    sqlString = $@" update UsersMaster_1938 set Password_Hash='{newPassword}' where [User_Name]=N'{userName}'";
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


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllUser(FormRole formRole)
        {

            string sqlString = $@"select u.*,STUFF((SELECT ',' + R.Role_Name FROM RoleMaster_1940 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
                                        FROM dbo.SplitString(u.Role_Id, ',')) FOR XML PATH('') ) ,1,1,'') as Role_Name,d.District_Name  from UsersMaster_1938 u 
                                        left join District_Master_1966 d on u.Address_District=d.Id 
                                        where 
										CONCAT(',', CAST(u.Role_Id AS VARCHAR(100)), ',') like '%'+CONCAT(',','{(int)formRole}', ',')+'%'";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);
            return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
        }

        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllUser(params FormRole[] formRoles)
        {

            string roleIds = string.Join(",", formRoles.Select(x => (int)x).ToList());

            string sqlString = $@"select distinct u.*,STUFF((SELECT ',' + R.Role_Name FROM RoleMaster_1940 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
                                        FROM dbo.SplitString(u.Role_Id, ',')) FOR XML PATH('') ) ,1,1,'') as Role_Name,d.District_Name  from UsersMaster_1938 u 
                                        left join District_Master_1966 d on u.Address_District=d.Id 
										WHERE EXISTS (SELECT 1
                                FROM dbo.SplitString(u.Role_Id, ',') AS roles
                                WHERE CAST(roles.Item AS INTEGER) IN ({roleIds}))";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);
            return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status = true, Message = AppMessage.Success, Data = result };
        }
    }
}
