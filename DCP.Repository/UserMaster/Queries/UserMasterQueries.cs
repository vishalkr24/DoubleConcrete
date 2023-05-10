using Dapper;
using DCP.ViewModel.UserMaster;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DCP.Repository.UserMaster.Queries
{
    public class UserMasterQueries : IUserMasterQueries
    {
        private readonly DCPDbContext _DCPDbContext;
        private readonly IConfiguration _configuration;
        int queryTimeoutInSeconds = 240;
        public UserMasterQueries(DCPDbContext DCPDbContext,  IConfiguration _configuration)
        {
            _DCPDbContext = DCPDbContext;
            this._configuration = _configuration;
        }


        //public bool CheckUserExists(string username)
        //{
        //    var userdata = (from tempuser in _DCPDbContext.UserMasters
        //                    where tempuser.UserName == username
        //                    select tempuser).Any();

        //    return userdata;
        //}

        public bool CheckUserExists(string username)
        {
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnection")))
            {
                var para = new DynamicParameters();
                para.Add("@formID", "208484");
                para.Add("@Columnsname", "*");
                para.Add("@WhererCondition", "UserName='" + username+"'");
                var data = con.Query<object>("Sp_GetFormTableDataDCP", para, commandType: CommandType.StoredProcedure).Any();
                if (data == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }

        }




        public bool CheckEmailExists(string emailid)
        {
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnection")))
            {
                var para = new DynamicParameters();
                para.Add("@formID", "208484");
                para.Add("@Columnsname", "*");
                para.Add("@WhererCondition", "EmailId='" + emailid + "'");
                var data = con.Query<object>("Sp_GetFormTableDataDCP", para, commandType: CommandType.StoredProcedure).Any();
                if (data == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }



            //var userdata = (from tempuser in _DCPDbContext.UserMasters
            //                where tempuser.EmailId == emailid
            //                select tempuser).Any();

            //return userdata;
        }
        public bool CheckMobileNoExists(string mobileno)
        {
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnection")))
            {
                var para = new DynamicParameters();
                para.Add("@formID", "208484");
                para.Add("@Columnsname", "*");
                para.Add("@WhererCondition", "MobileNo='" + mobileno + "'");
                var data = con.Query<object>("Sp_GetFormTableDataDCP", para, commandType: CommandType.StoredProcedure).Any();
                if (data == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }



            //MobileNo
            //var userdata = (from tempuser in _DCPDbContext.UserMasters
            //                where tempuser.MobileNo == mobileno
            //                select tempuser).Any();

            //return userdata;
        }

        //public CommonUserDetailsViewModel GetCommonUserDetailsbyUserName(string username)
        //{
        //    var userdata = (from tempuser in _DCPDbContext.UserMasters
        //                    join assignedRoles in _DCPDbContext.AssignedRoles on tempuser.UserId equals assignedRoles.UserId
        //                    join roleMaster in _DCPDbContext.RoleMasters on assignedRoles.RoleId equals roleMaster.RoleId
        //                    where tempuser.UserName == username
        //                    select new CommonUserDetailsViewModel()
        //                    {
        //                        FirstName = tempuser.FirstName,
        //                        EmailId = tempuser.EmailId,
        //                        LastName = tempuser.LastName,
        //                        RoleId = roleMaster.RoleId,
        //                        Id = tempuser.UserId,
        //                        RoleName = roleMaster.RoleName,
        //                        Status = tempuser.Status,
        //                        UserName = tempuser.UserName,
        //                        PasswordHash = tempuser.PasswordHash,
        //                        MobileNo = tempuser.MobileNo
        //                    }).FirstOrDefault();

        //    return userdata;
        //}

        



        public CommonUserDetailsViewModel GetCommonUserDetailsbyUserName(string username)
        {
            using (SqlConnection db = new SqlConnection(_configuration.GetConnectionString("DatabaseConnection")))
            {
                string sql = "select u.Id,u.UserName,u.FirstName,u.LastName,u.EmailId,u.PasswordHash,u.MobileNo,u.Status,u.RoleId,R.RoleName from  UsersMaster_1915  u inner join RoleMaster_1916 R on  u.RoleId=R.Id where u.UserName=@UserName";
                var parameters = new DynamicParameters();
                parameters.Add("@UserName", username);
                db.Open();
                CommonUserDetailsViewModel data = new CommonUserDetailsViewModel();
                data=db.QueryFirstOrDefault<CommonUserDetailsViewModel>(sql, parameters);                
                return data;




                //db.Open();
                //var Parameters = new DynamicParameters();
                //Parameters.Add("@formID", "208484");
                //Parameters.Add("@Columnsname", "*");
                //Parameters.Add("@WhererCondition", "UserName='" + username + "'");
                //CommonUserDetailsViewModel data = new CommonUserDetailsViewModel();
                //data = db.QueryFirstOrDefault<CommonUserDetailsViewModel>("Sp_GetFormTableDataDCP", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);
                //return data;
            }
        }


        public CommonUserDetailsViewModel GetCommonUserDetailsbyUserId(long userId)
        {
            using (SqlConnection db = new SqlConnection(_configuration.GetConnectionString("DatabaseConnection")))
            {
                db.Open();
                var Parameters = new DynamicParameters();
                Parameters.Add("@formID", "208484");
                Parameters.Add("@Columnsname", "*");
                Parameters.Add("@WhererCondition", "Id='" + userId + "'");
                CommonUserDetailsViewModel data = new CommonUserDetailsViewModel();
                data = db.QueryFirstOrDefault<CommonUserDetailsViewModel>("Sp_GetFormTableDataDCP", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);
                return data;
            }
        }



        //public CommonUserDetailsViewModel GetCommonUserDetailsbyUserId(long userId)
        //{
        //    var userdata = (from tempuser in _DCPDbContext.UserMasters
        //                    join assignedRoles in _DCPDbContext.AssignedRoles on tempuser.UserId equals assignedRoles.UserId
        //                    join roleMaster in _DCPDbContext.RoleMasters on assignedRoles.RoleId equals roleMaster.RoleId
        //                    where tempuser.UserId == userId
        //                    select new CommonUserDetailsViewModel()
        //                    {
        //                        FirstName = tempuser.FirstName,
        //                        EmailId = tempuser.EmailId,
        //                        LastName = tempuser.LastName,
        //                        RoleId = roleMaster.RoleId,
        //                        Id = tempuser.UserId,
        //                        RoleName = roleMaster.RoleName,
        //                        Status = tempuser.Status,
        //                        UserName = tempuser.UserName,
        //                        PasswordHash = tempuser.PasswordHash,
        //                        MobileNo = tempuser.MobileNo
        //                    }).FirstOrDefault();

        //    return userdata;
        //}
    }
}
