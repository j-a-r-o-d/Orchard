using System;
using Orchard.Mvc;
using Orchard.Mvc.Extensions;
using Microsoft.AspNetCore.Http;


namespace Orchard.Themes
{
    public class CurrentThemeWorkContext : IWorkContextStateProvider
    {
        private readonly IThemeManager _themeManager;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        public CurrentThemeWorkContext(IThemeManager themeManager, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        {
            _themeManager = themeManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public Func<WorkContext, T> Get<T>(string name)
        {
            if (name == "CurrentTheme") {
                HttpContext context = _httpContextAccessor.HttpContext;
                var currentTheme = context != null && context.Request != null
                    ? _themeManager.GetRequestTheme(context.Request.RequestContext)
                    : null;

                return ctx => (T)(object)currentTheme;
            }
            return null;
        }
    }
}
