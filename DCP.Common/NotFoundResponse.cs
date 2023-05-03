using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Common
{
    public class NotFoundResponse : ApiResponse
    {
        public NotFoundResponse()
            : base(404, HttpStatusCode.NotFound.ToString())
        {
        }


        public NotFoundResponse(string message)
            : base(404, HttpStatusCode.NotFound.ToString(), message)
        {
        }
    }
}
