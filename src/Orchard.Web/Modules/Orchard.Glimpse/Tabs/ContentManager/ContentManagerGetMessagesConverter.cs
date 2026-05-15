using System.Collections.Generic;
using Orchard.Glimpse.Extensions;

// Glimpse.Core.Extensibility.SerializationConverter and Glimpse.Core.Tab.Assist.TabSection
// have no .NET 8.0 equivalent. This converter returns the raw message list.
namespace Orchard.Glimpse.Tabs.ContentManager {
    public class ContentManagerGetMessagesConverter {
        public object Convert(IEnumerable<ContentManagerGetMessage> messages) {
            return messages;
        }
    }
}
