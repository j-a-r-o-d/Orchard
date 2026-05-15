using System.Linq;
using Orchard.Mvc.Filters;
using Orchard.UI.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Routing;


namespace Orchard.Themes {
    public class ThemeFilter : FilterProvider, IActionFilter, IResultFilter {
        public void OnActionExecuting(ActionExecutingContext filterContext) {
            var attribute = GetThemedAttribute(filterContext.ActionDescriptor);
            if (AdminFilter.IsApplied(filterContext.HttpContext)) {
                // admin are themed by default
                if (attribute == null || attribute.Enabled) {
                    Apply(filterContext.HttpContext);
                }
            }
            else {
                // non-admin are explicitly themed
                // Don't layout the result if it's not an Admin controller and it's disabled
                if (attribute != null && attribute.Enabled) {
                    Apply(filterContext.HttpContext);
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext filterContext) {}

        public void OnResultExecuting(ResultExecutingContext filterContext) {
        }

        public void OnResultExecuted(ResultExecutedContext filterContext) {}

        public static void Apply(HttpContext context) {
            // the value isn't important
            context.Items[typeof(ThemeFilter)] = null;
        }

        public static void Disable(HttpContext context) {
            context.Items.Remove(typeof(ThemeFilter));
        }

        public static bool IsApplied(HttpContext context) {
            return context.Items.Contains(typeof (ThemeFilter));
        }

        private static ThemedAttribute GetThemedAttribute(ActionDescriptor descriptor) {
            return descriptor.EndpointMetadata
                .OfType<ThemedAttribute>()
                .FirstOrDefault();
        }
    }
}
