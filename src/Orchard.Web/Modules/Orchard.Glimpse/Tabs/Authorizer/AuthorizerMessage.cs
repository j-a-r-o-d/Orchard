using System;
using Orchard.Glimpse.Models;

// Glimpse.Core.Message.MessageBase has no .NET 8.0 equivalent. Plain DTO.
namespace Orchard.Glimpse.Tabs.Authorizer {
    public class AuthorizerMessage : IDurationMessage {
        public string Message { get; set; }
        public IContent Content { get; set; }
        public Permission Permission { get; set; }
        public bool Result { get; set; }
        public TimeSpan Duration { get; set; }
    }
}