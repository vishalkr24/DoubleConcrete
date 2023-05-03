using DCP.Entities.Rolemasters;
using DCP.Entities.UserMaster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository
{
    public  class DCPDbContext : DbContext
    {

        public DCPDbContext(DbContextOptions<DCPDbContext> options) : base(options)
        {

        }
        public DbSet<Entities.UserMaster.UserMaster> UserMasters { get; set; }
        public DbSet<AssignedRoles> AssignedRoles { get; set; }
        public DbSet<UserTokens> UserTokens { get; set; }
        public DbSet<RoleMaster> RoleMasters { get; set; }
        public DbSet<Entities.ItemMaster.ItemMaster> ItemMaster { get; set; }
    }
}
