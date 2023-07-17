using DCP.DTO.AuthViewModel;
using DCP.DTO.Common;
using DCP.Models;
using DCP.Security;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;

namespace DCP.Controllers.API.v1
{
    [AllowAnonymous]
    public class AuthenticateController : ApiController
    {
        private readonly IAuthService authService;

        public AuthenticateController(IAuthService authService)
        {
            this.authService = authService;
        }
    }
}

