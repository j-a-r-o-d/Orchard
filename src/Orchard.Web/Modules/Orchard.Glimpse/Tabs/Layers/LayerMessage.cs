using System;
using Orchard.Glimpse.Models;

// Glimpse.Core.Message.MessageBase has no .NET 8.0 equivalent. Plain DTO.
namespace Orchard.Glimpse.Tabs.Layers {
    public class LayerMessage : IDurationMessage {
        public string Name { get; set; }
        public string Rule { get; set; }
        public bool Active { get; set; }
        public string EditUrl { get; set; }
        public TimeSpan Duration { get; set; }
    }
}