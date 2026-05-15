using System.Collections.Generic;
using Orchard.Glimpse.Models;

// Glimpse.Core.Tab.Assist.TabSection has no .NET 8.0 equivalent.
// AddTimingSummary is a no-op stub — timing data is present on the message DTOs.
namespace Orchard.Glimpse.Extensions {
    public static class TabSectionExtensions {
        public static void AddTimingSummary(this object section, IEnumerable<IDurationMessage> messages) {
            // No-op: Glimpse TabSection is not available on .NET 8.0.
        }
    }
}
