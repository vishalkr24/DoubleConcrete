using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Service.IRepository
{
    public interface IUserIdentity
    {
        string UserName { get; }
        string Role { get; }
        int GetUserId();
        string GetRole();
        string GetEmail();
    }
}
