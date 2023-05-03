using DCP.Entities.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Command
{
    public interface IAssignedRolesCommand
    {
        void Add(AssignedRoles assignedRoles);
        void Update(AssignedRoles assignedRoles);
    }
}
