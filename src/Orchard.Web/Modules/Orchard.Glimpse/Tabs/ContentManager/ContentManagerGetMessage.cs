using System;
using Orchard.ContentManagement;
using Orchard.Glimpse.Models;

// Glimpse.Core.Message.MessageBase has no .NET 8.0 equivalent. Plain DTO.
namespace Orchard.Glimpse.Tabs.ContentManager {
    public class ContentManagerGetMessage : IDurationMessage {
        public int ContentId { get; set; }
        public string Name { get; set; }
        public string ContentType { get; set; }
        public VersionOptions VersionOptions { get; set; }
        public TimeSpan Duration { get; set; }
    }
}