using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;


namespace DCP.Repository.UserMaster.Command
{
    public class UserMasterCommand : IUserMasterCommand
    {
        private readonly DCPDbContext _DCPDbContext;

        public UserMasterCommand(DCPDbContext DCPDbContext)
        {
            _DCPDbContext = DCPDbContext;
        }

        public void Add(Entities.UserMaster.UserMaster usermaster)
        {
            _DCPDbContext.UserMasters.Add(usermaster);
        }

        public void Update(Entities.UserMaster.UserMaster usermaster)
        {
            _DCPDbContext.Entry(usermaster).State = EntityState.Modified;
        }

        public void ChangeUserStatus(Entities.UserMaster.UserMaster usermaster)
        {
            _DCPDbContext.Entry(usermaster).State = EntityState.Modified;
        }

        public void UpdatePasswordandHistory(long userId, string passwordHash, string passwordSalt, string processType)
        {
            var parameters = new List<SqlParameter>() {
                new SqlParameter
                {
                    ParameterName = "@UserId", Value=userId
                },
                new SqlParameter
                {
                    ParameterName = "@PasswordHash", Value=passwordHash
                }, new SqlParameter
                {
                    ParameterName = "@PasswordSalt", Value=passwordSalt
                }, new SqlParameter
                {
                    ParameterName = "@ProcessType", Value=processType
                }
            };
            
            //_DCPDbContext.Database.ExecuteSqlRaw("EXECUTE Usp_UpdatePassword @UserId,@PasswordHash,@PasswordSalt,@ProcessType",parameters);
        }
    }
}
