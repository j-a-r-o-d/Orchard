using System.Collections.Generic;
using System.Security.Claims;
using System.Web.Helpers;
using Orchard.Environment.Extensions;
using Orchard.Owin;
using Owin;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace Orchard.OpenId.OwinMiddlewares {
    [OrchardFeature("Orchard.OpenId")]
    public class OpenId : IOwinMiddlewareProvider
    {
        public IEnumerable<OwinMiddlewareRegistration> GetOwinMiddlewares()
        {
            var cookieOptions = new CookieAuthenticationOptions();
            var authenticationType = CookieAuthenticationDefaults.AuthenticationType;

            AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.NameIdentifier;

            return new List<OwinMiddlewareRegistration> {
                new OwinMiddlewareRegistration {
                    Priority = "9",
                    Configure = app => {
                        app.SetDefaultSignInAsAuthenticationType(authenticationType);
                        app.UseCookieAuthentication(cookieOptions);
                    }
                }
            };
        }
    }
}