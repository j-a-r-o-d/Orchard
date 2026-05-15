using Orchard.Layouts.Filters;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Http;


namespace Orchard.Layouts.Services {
    public class CurrentControllerAccessor : ICurrentControllerAccessor {
        private readonly HttpContext _httpContext;

        public CurrentControllerAccessor(HttpContext httpContext) {
            _httpContext = httpContext;
        }

        public Controller CurrentController {
            get { return (Controller) _httpContext.Items[ControllerAccessorFilter.CurrentControllerKey]; }
        }
    }
}