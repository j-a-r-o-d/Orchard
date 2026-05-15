using System.Collections.Generic;
using System.Linq;

// Glimpse.Core.Extensibility (TabBase, ITabSetup, IKey, ILayoutControl, ITabContext) has no
// .NET 8.0 equivalent. This tab is a no-op stub. For diagnostics tabs consider MiniProfiler.
namespace Orchard.Glimpse.Tabs.Authorizer {
    public class AuthorizerTab {
        public object GetData(IEnumerable<AuthorizerMessage> messages) {
            var list = messages?.ToList();
            return list != null && list.Any() ? (object)list : null;
        }

        public string Name => "Authorizer";
        public string Key => "glimpse_orchard_authorizer";
    }
}
