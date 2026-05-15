using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Orchard.WebApi.Filters {
    public class OrchardApiAuthorizationFilterDispatcher : IAuthorizationFilter {
        private readonly IWorkContextAccessor _workContextAccessor;

        public bool AllowMultiple { get; private set; }

        public OrchardApiAuthorizationFilterDispatcher(IWorkContextAccessor workContextAccessor) {
            _workContextAccessor = workContextAccessor;
        }

        public void OnAuthorization(AuthorizationFilterContext context) {
            var workContext = _workContextAccessor.GetContext();

            foreach (var actionFilter in workContext.Resolve<IEnumerable<IApiFilterProvider>>().OfType<IAuthorizationFilter>()) {
                actionFilter.OnAuthorization(context);
            }
        }
    }
}
