using DCP.Repository.FormGenerator;
using DCP.Repository.UserMaster.Command;
using DCP.Repository.UserMaster.Queries;
using Microsoft.Extensions.Configuration;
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
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<IUnitOfWorkEntityFramework, UnitOfWorkEntityFramework>();
            services.AddTransient<IUnitOfWorkDapper, UnitOfWorkDapper>();
            services.AddTransient<IUserMasterQueries, UserMasterQueries>();
            services.AddTransient<IUserTokensQueries, UserTokensQueries>();
            services.AddTransient<IUnitOfWorkEntityFramework, UnitOfWorkEntityFramework>();
            services.AddTransient<IFormData, FormData>();
            return services;
        }
    }
}
                                                                        