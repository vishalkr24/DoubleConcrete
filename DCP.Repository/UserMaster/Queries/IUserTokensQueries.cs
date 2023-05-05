using DCP.Entities.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Queries
{
    public interface IUserTokensQueries
    {
        UserTokens GetUserSaltbyUserid(long userId);

    }
}
