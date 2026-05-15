using System;
using Orchard.Glimpse.Models;

// Glimpse.Core.Message.MessageBase has no .NET 8.0 equivalent. Plain DTO.
namespace Orchard.Glimpse.Tabs.Cache {
    public class CacheMessage : IDurationMessage {
        public string Action { get; set; }
        public string Key { get; set; }
        public object Value { get; set; }
        public string Result { get; set; }
        public TimeSpan? ValidFor { get; set; }
        public TimeSpan Duration { get; set; }
    }
}