using NLog;
using NLog.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DCP.Controllers
{
    public class ErrorController : BaseController
    {

        // GET: Error
        public ActionResult NotFound()
        {
            return View();
        }
        public ActionResult internalerror()
        {
            return View();
        }
    }
}