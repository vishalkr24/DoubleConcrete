using AutoMapper;
using DCP.Mappings;
using DCP.Service.IRepository;
using DCP.Service.Repository;
using System;
using System.Web.Http;
using System.Web.Mvc;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace DCP
{
    /// <summary>
    /// Specifies the Unity configuration for the main container.
    /// </summary>
    public static class UnityConfig
    {
        #region Unity Container
        private static Lazy<IUnityContainer> container =
          new Lazy<IUnityContainer>(() =>
          {
              var container = new UnityContainer();
              RegisterTypes(container);
              return container;
          });

        /// <summary>
        /// Configured Unity Container.
        /// </summary>
        public static IUnityContainer Container => container.Value;
        #endregion

        /// <summary>
        /// Registers the type mappings with the Unity container.
        /// </summary>
        /// <param name="container">The unity container to configure.</param>
        /// <remarks>
        /// There is no need to register concrete types such as controllers or
        /// API controllers (unless you want to change the defaults), as Unity
        /// allows resolving a concrete type even if it was not previously
        /// registered.
        /// </remarks>
        public static void RegisterTypes(IUnityContainer container)
        {
            // NOTE: To load from web.config uncomment the line below.
            // Make sure to add a Unity.Configuration to the using statements.
            // container.LoadConfiguration();

            // TODO: Register your type's mappings here.
            var mapper = AutoMapperConfiguration.InitializeAutoMapper().CreateMapper();
            container.RegisterInstance<IMapper>(mapper);
            container.RegisterType<IFormAPIRepository, FormAPIRepository>();
            container.RegisterType<IAuthService, AuthService>();
            container.RegisterType<ISqlFunction, SqlFunction>();           
            container.RegisterType<IUserIdentity, UserIdentity>();           
            container.RegisterType<IAdminService, AdminService>();
            container.RegisterType<ISuperadminService, SuperadminService>();
            container.RegisterType<IOperatorService, OperatorService>();
            container.RegisterType<ISalespersonService, SalesPersonService>(); 
            container.RegisterType<ICustomerService, CustomerService>(); 
            container.RegisterType<IGaisStationService, GaisStationService>(); 
            container.RegisterType<IRepairShoprService, RepairShopService>(); 
            container.RegisterType<ITrailerDriverService, TrailerDriverService>(); 
            container.RegisterType<IDeliveryDriverService, DeliveryDriverService>(); 
            container.RegisterType<IParttimeUserService, ParttimeUserService>();
            container.RegisterType<IInvoiceService, InvoiceService>();
            container.RegisterType<IReportsService, ReportsService>();
            container.RegisterType<IWhatsappService, WhatsappService>();

            //DependencyResolver.SetResolver(new Unity.Mvc5.UnityDependencyResolver(container));
            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}