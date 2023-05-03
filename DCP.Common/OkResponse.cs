using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DCP.Common
{
    public class OkResponse : ApiResponse
    {
        public OkResponse()
            : base(200, HttpStatusCode.OK.ToString())
        {
        }


        public OkResponse(string message)
            : base(200, HttpStatusCode.OK.ToString(), message)
        {
        }

        public OkResponse(string message, object result)
          : base(200, HttpStatusCode.OK.ToString(), message, result)
        {
        }
    }
}
