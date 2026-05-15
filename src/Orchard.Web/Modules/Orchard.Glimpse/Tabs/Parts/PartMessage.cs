using System;
using Orchard.ContentManagement.MetaData.Models;
using Orchard.Glimpse.Models;

// Glimpse.Core.Message.MessageBase has no .NET 8.0 equivalent. Plain DTO.
namespace Orchard.Glimpse.Tabs.Parts {
    public class PartMessage : IDurationMessage {
        public int ContentId { get; set; }
        public ContentPartDefinition PartDefinition { get; set; }
        public string DisplayType { get; set; }
        public string ContentName { get; set; }
        public string ContentType { get; set; }
        public TimeSpan Duration { get; set; }
    }
}