using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Orchard.WebApi.Filters {
    public class OrchardApiExceptionFilterDispatcher : IExceptionFilter {
        private readonly IWorkContextAccessor _workContextAccessor;

        public OrchardApiExceptionFilterDispatcher(IWorkContextAccessor workContextAccessor) {
            _workContextAccessor = workContextAccessor;
        }

        public bool AllowMultiple { get; private set; }

        public void OnException(ExceptionContext actionExecutedContext) {
            var workContext = _workContextAccessor.GetContext();

            foreach (var exceptionFilter in workContext.Resolve<IEnumerable<IApiFilterProvider>>().OfType<IExceptionFilter>()) {
                exceptionFilter.OnException(actionExecutedContext);
            }
        }
    }
}
