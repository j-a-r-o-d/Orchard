using System.Collections.Generic;
using Orchard.Glimpse.Extensions;

// Glimpse.Core.Extensibility.SerializationConverter and Glimpse.Core.Tab.Assist.TabSection
// have no .NET 8.0 equivalent. This converter returns the raw message list.
namespace Orchard.Glimpse.Tabs.Parts {
    public class PartMessagesConverter {
        public object Convert(IEnumerable<PartMessage> messages) {
            return messages;
        }
    }
}
