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


        public async Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllUser(FormRole formRole) {

            string sqlString = $@"select u.*,STUFF((SELECT ',' + R.Role_Name FROM RoleMaster_1940 AS R WHERE Id in (SELECT CAST(Item AS INTEGER)
                                        FROM dbo.SplitString(u.Role_Id, ',')) FOR XML PATH('') ) ,1,1,'') as Role_Name,d.District_Name  from UsersMaster_1938 u 
                                        left join District_Master_1966 d on u.Address_District=d.Id 
                                        where 
										CONCAT(',', CAST(u.Role_Id AS VARCHAR(100)), ',') like '%'+CONCAT(',','{(int) formRole}', ',')+'%'";
            var result = await sqlFunction.ExecuteSqlQuery(sqlString);
            return new AddUpdateDelete<List<IDictionary<string, object>>>() { Status=true,Message=AppMessage.Success,Data=result};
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
