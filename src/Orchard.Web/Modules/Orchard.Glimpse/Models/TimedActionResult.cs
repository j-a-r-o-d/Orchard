// Glimpse.Core.Extensibility.TimerResult has no .NET 8.0 equivalent.
// TimerResult is now a plain struct holding a System.TimeSpan Duration.

namespace Orchard.Glimpse.Models {
    public class TimerResult {
        public System.TimeSpan Duration { get; set; }
    }

    public class TimedActionResult<T> {
        public TimedActionResult() {
            TimerResult = new TimerResult();
        }

        public TimerResult TimerResult { get; set; }
        public T ActionResult { get; set; }
    }
}
