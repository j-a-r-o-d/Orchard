using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Orchard.Glimpse {
    public static class GlimpseHelpers {
        /// <summary>
        /// Appends a returnUrl query-string parameter pointing to the current request path.
        /// Migrated from System.Web / classic UrlHelper to ASP.NET Core IUrlHelper.
        /// </summary>
        public static string AppendReturnUrl(string path, IUrlHelper urlHelper) {
            var httpContext = urlHelper.ActionContext?.HttpContext;
            var request = httpContext?.Request;

            if (request == null) {
                return path;
            }

            var currentPath = request.Path.Value ?? string.Empty;
            var uriBuilder = new UriBuilder {
                Scheme = request.Scheme,
                Host = request.Host.Host,
                Port = request.Host.Port ?? -1,
                Path = path
            };

            var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(uriBuilder.Query);
            uriBuilder.Query = "returnUrl=" + Uri.EscapeDataString(currentPath);

            return uriBuilder.ToString();
        }
    }
}
