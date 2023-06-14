using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Threading;
using System.Web;
using System.Web.Http.Filters;

namespace MOODIES_CARE.Security
{
    public class ApiKeyAuthenticationAttribute : Attribute, IAuthenticationFilter
    {
        public bool AllowMultiple => throw new NotImplementedException();

        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {
            // Check if the request contains an "apikey" query parameter
            var apiKey = context.Request.Headers.GetValues("apikey").FirstOrDefault();

            // If the API key is not found or invalid, return unauthorized status code
            if (string.IsNullOrEmpty(apiKey) || !ValidateApiKey(apiKey))
            {
                context.ErrorResult = new AuthenticationFailureResult("Invalid API key", context.Request);
                return;
            }

            // If the API key is valid, set the current principal
            var identity = new GenericIdentity(apiKey);
            var principal = new GenericPrincipal(identity, new string[0]);
            Thread.CurrentPrincipal = principal;
            HttpContext.Current.User = principal;
        }

        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
        {
            return Task.FromResult(0);
        }

        private bool ValidateApiKey(string apiKey)
        {
            // Implement your own logic to validate the API key here
            // For example, check if the API key exists in the database
            // or if it matches a predefined value
            return apiKey == "";
        }
    }

}