using DCP.Controllers;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace DCP
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.NameIdentifier;
        }
        //protected void Application_Error()
        //{
        //    var ex = Server.GetLastError();
        //    var httpException = ex as HttpException;
        //    //logger.Info(ex.Message.ToString() + Environment.NewLine + DateTime.Now);                      
        //    if (httpException != null)
        //    {
        //        Response.StatusCode = httpException.GetHttpCode();
        //        HttpContext.Current.ClearError();
        //        if (Response.StatusCode == 401)
        //        {
        //            Response.Redirect("~/Account/login", false);
        //        }
        //        if (Response.StatusCode == 404)
        //        {
        //            Response.Redirect("~/error/notfound", false);
        //        }
        //        if (Response.StatusCode == 500)
        //        {
        //            Response.Redirect("~/error/internalerror", false);
        //        }
        //        else
        //        {
        //            logger.Error(ex);
        //        }
        //    }
        //    else
        //    {
        //        logger.Error(ex);
        //    }

        //    //Response.Redirect("~/Error/ Index", false);

        //}

    }
}
