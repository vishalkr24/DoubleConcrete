using DCP.Repository.UserMaster.Command;
using DCP.Repository.UserMaster.Queries;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Repository
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepository(this IServiceCollection services)
        {

            services.AddTransient<IUserMasterQueries, UserMasterQueries>();
            services.AddTransient<IUserTokensQueries, UserTokensQueries>();           
            services.AddTransient<IUnitOfWorkEntityFramework, UnitOfWorkEntityFramework>();
            services.AddTransient<IUnitOfWorkDapper, UnitOfWorkDapper>();


            return services;
        }
    }
}
    