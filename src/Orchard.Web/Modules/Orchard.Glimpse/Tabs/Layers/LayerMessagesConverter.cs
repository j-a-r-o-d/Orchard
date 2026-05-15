using System.Collections.Generic;
using Orchard.Glimpse.Extensions;

// Glimpse.Core.Extensibility.SerializationConverter and Glimpse.Core.Tab.Assist.TabSection
// have no .NET 8.0 equivalent. This converter returns the raw message list.
namespace Orchard.Glimpse.Tabs.Layers {
    public class LayerMessagesConverter {
        public object Convert(IEnumerable<LayerMessage> messages) {
            return messages;
        }
    }
}
