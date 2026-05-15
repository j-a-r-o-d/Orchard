using System.Collections.Generic;
using Orchard.Glimpse.Extensions;

// Glimpse.Core.Extensibility.SerializationConverter and Glimpse.Core.Tab.Assist.TabSection
// have no .NET 8.0 equivalent. This converter returns the raw message list.
namespace Orchard.Glimpse.Tabs.Authorizer {
    public class AuthorizerMessagesConverter {
        public object Convert(IEnumerable<AuthorizerMessage> messages) {
            return messages;
        }
    }
}
