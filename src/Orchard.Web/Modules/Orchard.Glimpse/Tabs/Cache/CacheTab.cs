using System.Collections.Generic;
using System.Linq;

// Glimpse.Core.Extensibility (TabBase, ITabSetup, IKey, ILayoutControl) has no .NET 8.0
// equivalent. This tab is a no-op stub.
namespace Orchard.Glimpse.Tabs.Cache {
    public class CacheTab {
        public object GetData(IEnumerable<CacheMessage> messages) {
            var list = messages?.ToList();
            return list != null && list.Any() ? (object)list : null;
        }

        public string Name => "Cache Service";
        public string Key => "glimpse_orchard_cache";
    }
}
