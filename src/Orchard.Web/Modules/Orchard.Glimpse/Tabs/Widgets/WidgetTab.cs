using System.Collections.Generic;
using System.Linq;

// Glimpse.Core.Extensibility (TabBase, ITabSetup, IKey) has no .NET 8.0 equivalent.
// This tab is a no-op stub.
namespace Orchard.Glimpse.Tabs.Widgets {
    public class WidgetTab {
        public object GetData(IEnumerable<WidgetMessage> messages) {
            var list = messages?.ToList();
            return list != null && list.Any() ? (object)list : null;
        }

        public string Name => "Widgets";
        public string Key => "glimpse_orchard_widgets";
    }
}
