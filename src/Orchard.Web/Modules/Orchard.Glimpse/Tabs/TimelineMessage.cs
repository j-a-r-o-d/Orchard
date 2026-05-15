using System;

// Glimpse.Core.Message (MessageBase / ITimelineMessage) has no .NET 8.0 equivalent.
// TimelineMessage is now a plain DTO holding the same data fields.

namespace Orchard.Glimpse.Tabs {
    public class TimelineMessage {
        public TimeSpan Offset { get; set; }
        public TimeSpan Duration { get; set; }
        public DateTime StartTime { get; set; }
        public string EventName { get; set; }
        public string EventCategory { get; set; }
        public string EventSubText { get; set; }
    }
}
