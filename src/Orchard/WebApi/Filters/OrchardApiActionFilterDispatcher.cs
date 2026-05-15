using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Orchard.WebApi.Filters {
    public class OrchardApiActionFilterDispatcher : IAsyncActionFilter {
        public async Task OnActionExecutionAsync(ActionExecutingContext actionContext, ActionExecutionDelegate next) {
            var workContext = actionContext.HttpContext.RequestServices.GetService<IWorkContextAccessor>()?.GetContext();

            if (workContext != null) {
                foreach (var actionFilter in workContext.Resolve<IEnumerable<IApiFilterProvider>>().OfType<IAsyncActionFilter>()) {
                    await actionFilter.OnActionExecutionAsync(actionContext, next);
                }
            }

            await next();
        }
    }
}
