using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Service.IRepository
{
    public interface IAuthService
    {
        Task<AddUpdateDelete<IDictionary<string, object>>> GetUser(string email, string password, bool isToken=false);
        Task<AddUpdateDelete<IDictionary<string, object>>> GetUser(string userName);
        Task<AddUpdateDelete> SendresetpasswordLink(string UserName, string Email);
        Task<AddUpdateDelete> GetToken(string token);
        Task<AddUpdateDelete> ResetPassword(string token, string userName, string newPassword);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllUser(FormRole formRole);
        Task<AddUpdateDelete<List<IDictionary<string, object>>>> GetAllUser(params FormRole[] formRoles);
    }
}
