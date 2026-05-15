using Microsoft.AspNetCore.Http;
using NHibernate.Connection;
using NHibernate.Driver;

// HttpContext.Current is not available on .NET 8.0. GlimpseConnectionProvider now uses
// IHttpContextAccessor via dependency injection.
// Glimpse SQL wrapping is removed (no .NET 8.0 Glimpse.Ado equivalent);
// the provider simply returns the standard underlying driver.
namespace Orchard.Glimpse.ADO {
    public class GlimpseConnectionProvider : DriverConnectionProvider, IConnectionProvider {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GlimpseConnectionProvider() { }

        public GlimpseConnectionProvider(IHttpContextAccessor httpContextAccessor) {
            _httpContextAccessor = httpContextAccessor;
        }

        public new IDriver Driver {
            get {
                var originalDriver = base.Driver;

                // GlimpseDriver wrapping disabled: Glimpse.Ado has no .NET 8.0 equivalent.
                // Return the original driver directly.
                return originalDriver;
            }
        }
    }
}
