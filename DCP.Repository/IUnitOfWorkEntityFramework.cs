using DCP.Repository.UserMaster.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository
{
    public interface IUnitOfWorkEntityFramework
    {
        IUserMasterCommand UserMasterCommand { get; }
        IAssignedRolesCommand AssignedRolesCommand { get; }
        IUserTokensCommand UserTokensCommand { get; }
        //IMoviesCommand MoviesCommand { get; }
        bool Commit();
        void Dispose();
    }
}
