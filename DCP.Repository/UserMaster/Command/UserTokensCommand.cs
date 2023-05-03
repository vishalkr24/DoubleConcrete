using DCP.Entities.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Command
{
    public class UserTokensCommand : IUserTokensCommand
    {
        private readonly DCPDbContext _DCPDbContext;
        public UserTokensCommand(DCPDbContext DCPDbContext)
        {
            _DCPDbContext = DCPDbContext;
        }

        public void Add(UserTokens userTokens)
        {
            _DCPDbContext.UserTokens.Add(userTokens);
        }
    }
}
