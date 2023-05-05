using DCP.Entities.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Queries
{
    public class UserTokensQueries : IUserTokensQueries
    {
        private readonly DCPDbContext _DCPDbContext;
        public UserTokensQueries(DCPDbContext DCPDbContext)
        {
            _DCPDbContext = DCPDbContext;
        }
        public UserTokens GetUserSaltbyUserid(long userId)
        {
            var usertoken = (from tempuser in _DCPDbContext.UserTokens
                             where tempuser.UserId == userId
                             select tempuser).FirstOrDefault();

            return usertoken;
        }
    }
}
