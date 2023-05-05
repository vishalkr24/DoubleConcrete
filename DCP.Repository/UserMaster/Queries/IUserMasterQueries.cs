using DCP.ViewModel.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Queries
{
    public interface IUserMasterQueries
    {
        bool CheckUserExists(string username);
        bool CheckEmailExists(string emailid);
        bool CheckMobileNoExists(string mobileno);
        CommonUserDetailsViewModel GetCommonUserDetailsbyUserName(string username);
        CommonUserDetailsViewModel GetCommonUserDetailsbyUserId(long userId);
    }
}
