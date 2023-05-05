using DCP.ViewModel.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Queries
{
    public class UserMasterQueries : IUserMasterQueries
    {
        private readonly DCPDbContext _DCPDbContext;
        public UserMasterQueries(DCPDbContext DCPDbContext)
        {
            _DCPDbContext = DCPDbContext;
        }

        public bool CheckUserExists(string username)
        {
            var userdata = (from tempuser in _DCPDbContext.UserMasters
                            where tempuser.UserName == username
                            select tempuser).Any();

            return userdata;
        }
        public bool CheckEmailExists(string emailid)
        {
            var userdata = (from tempuser in _DCPDbContext.UserMasters
                            where tempuser.EmailId == emailid
                            select tempuser).Any();

            return userdata;
        }
        public bool CheckMobileNoExists(string mobileno)
        {
            var userdata = (from tempuser in _DCPDbContext.UserMasters
                            where tempuser.MobileNo == mobileno
                            select tempuser).Any();

            return userdata;
        }

        public CommonUserDetailsViewModel GetCommonUserDetailsbyUserName(string username)
        {
            var userdata = (from tempuser in _DCPDbContext.UserMasters
                            join assignedRoles in _DCPDbContext.AssignedRoles on tempuser.UserId equals assignedRoles.UserId
                            join roleMaster in _DCPDbContext.RoleMasters on assignedRoles.RoleId equals roleMaster.RoleId
                            where tempuser.UserName == username
                            select new CommonUserDetailsViewModel()
                            {
                                FirstName = tempuser.FirstName,
                                EmailId = tempuser.EmailId,
                                LastName = tempuser.LastName,
                                RoleId = roleMaster.RoleId,
                                UserId = tempuser.UserId,
                                RoleName = roleMaster.RoleName,
                                Status = tempuser.Status,
                                UserName = tempuser.UserName,
                                PasswordHash = tempuser.PasswordHash,
                                MobileNo = tempuser.MobileNo
                            }).FirstOrDefault();

            return userdata;
        }

        public CommonUserDetailsViewModel GetCommonUserDetailsbyUserId(long userId)
        {
            var userdata = (from tempuser in _DCPDbContext.UserMasters
                            join assignedRoles in _DCPDbContext.AssignedRoles on tempuser.UserId equals assignedRoles.UserId
                            join roleMaster in _DCPDbContext.RoleMasters on assignedRoles.RoleId equals roleMaster.RoleId
                            where tempuser.UserId == userId
                            select new CommonUserDetailsViewModel()
                            {
                                FirstName = tempuser.FirstName,
                                EmailId = tempuser.EmailId,
                                LastName = tempuser.LastName,
                                RoleId = roleMaster.RoleId,
                                UserId = tempuser.UserId,
                                RoleName = roleMaster.RoleName,
                                Status = tempuser.Status,
                                UserName = tempuser.UserName,
                                PasswordHash = tempuser.PasswordHash,
                                MobileNo = tempuser.MobileNo
                            }).FirstOrDefault();

            return userdata;
        }
    }
}
