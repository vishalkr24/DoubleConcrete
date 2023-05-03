using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Common
{
    public class BadRequestResponse : ApiResponse
    {
        public BadRequestResponse()
            : base(400, HttpStatusCode.BadRequest.ToString())
        {
        }


        public BadRequestResponse(string message)
            : base(400, HttpStatusCode.BadRequest.ToString(), message)
        {
        }
    }
}
