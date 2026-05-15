using System;
using System.Web.Caching;
using System.Web.Hosting;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Http;


namespace Orchard.Mvc.ViewEngines.ThemeAwareness {
    public class ThemeViewLocationCache : IViewLocationCache {
        private readonly string _requestTheme;

        public ThemeViewLocationCache(string requestTheme) {
            _requestTheme = requestTheme;
        }

        private string AlterKey(string key) {
            return key + ":" + _requestTheme;
        }

        public string GetViewLocation(HttpContext httpContext, string key) {
            if (httpContext == null) {
                throw new ArgumentNullException("httpContext");
            }

            return (string)httpContext.Cache[AlterKey(key)];
        }

        public void InsertViewLocation(HttpContext httpContext, string key, string virtualPath) {
            if (httpContext == null) {
                throw new ArgumentNullException("httpContext");
            }

            httpContext.Cache.Insert(AlterKey(key), virtualPath, new CacheDependency(HostingEnvironment.MapPath("~/Themes")));
        }
    }
}
