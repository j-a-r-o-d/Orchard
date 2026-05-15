using Orchard.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;


namespace Orchard.Layouts.Filters {
    public class ControllerAccessorFilter : FilterProvider, IActionFilter {
        public const string CurrentControllerKey = "CurrentController";

        public void OnActionExecuting(ActionExecutingContext filterContext) {
            filterContext.HttpContext.Items[CurrentControllerKey] = filterContext.Controller;
        }

        public void OnActionExecuted(ActionExecutedContext filterContext) {}
    }
}