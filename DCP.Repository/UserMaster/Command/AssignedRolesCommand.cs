using DCP.Entities.UserMaster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository.UserMaster.Command
{
    public class AssignedRolesCommand : IAssignedRolesCommand
    {
        private readonly DCPDbContext _DCPDbContext;
        public AssignedRolesCommand(DCPDbContext DCPDbContext)
        {
            _DCPDbContext = DCPDbContext;
        }
        public void Add(AssignedRoles assignedRoles)
        {
            _DCPDbContext.AssignedRoles.Add(assignedRoles);
        }

        public void Update(AssignedRoles assignedRoles)
        {
            _DCPDbContext.Entry(assignedRoles).State = EntityState.Modified;
        }
    }
}
