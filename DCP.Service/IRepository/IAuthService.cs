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
        Task<AddUpdateDelete> userEmaillogin(string email, string password);
        Task<AddUpdateDelete> userPhonelogin(string phone, string password);
        Task<AddUpdateDelete> LoginWithExternalEmail(string email);
        Task<AddUpdateDelete> GetUser(string userName);
        Task<AddUpdateDelete> GetUserByEmail(string email);
       
        Task<AddUpdateDelete> GetToken(string token, string userName);
        Task<AddUpdateDelete> GetToken(string token);
        Task<AddUpdateDelete> UserVerificatiom(string token, string userName);
        //Task<AddUpdateDelete> forgotPassword(string email);
        Task<AddUpdateDelete> ResetPassword(string token, string userName, string newPassword);
        Task<AddUpdateDelete> GetUser(string userName, FormRole formRole);


        Task<AddUpdateDelete> CheckUserExists(string UserName);
        Task<AddUpdateDelete> GetCommonUserDetailsbyUserName(string UserName);






    }
}
