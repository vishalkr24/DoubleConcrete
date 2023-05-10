using Dapper;
using DCP.Entities.UserMaster;
using DCP.ViewModel.UserMaster;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Queries
{
    public class UserTokensQueries : IUserTokensQueries
    {
        private readonly DCPDbContext _DCPDbContext;

        private readonly IConfiguration _configuration;
        int queryTimeoutInSeconds = 240;
        public UserTokensQueries(DCPDbContext DCPDbContext, IConfiguration _configuration)
        {
            _DCPDbContext = DCPDbContext;
            this._configuration = _configuration;
        }

        //public UserTokens GetUserSaltbyUserid(long userId)
        //{
        //    var usertoken = (from tempuser in _DCPDbContext.UserTokens
        //                     where tempuser.UserId == userId
        //                     select tempuser).FirstOrDefault();

        //    return usertoken;
        //}


        public UserTokens GetUserSaltbyUserid(long userId)
        {
            using (SqlConnection db = new SqlConnection(_configuration.GetConnectionString("DatabaseConnection")))
            {
                db.Open();
                var Parameters = new DynamicParameters();
                Parameters.Add("@formID", "208487");
                Parameters.Add("@Columnsname", " top 1 *");
                Parameters.Add("@WhererCondition", "User_Id='" + userId + "' order by created_at desc");
                UserTokens data = new UserTokens();
                data = db.QueryFirstOrDefault<UserTokens>("Sp_GetFormTableDataDCP", Parameters, commandTimeout: queryTimeoutInSeconds, commandType: CommandType.StoredProcedure);
                return data;
            }
        }



    }
}
