using System;
using Orchard.Glimpse.Models;

namespace Orchard.Glimpse.Services {
    /// <summary>
    /// Service abstraction for timing and publishing diagnostic messages.
    /// Glimpse 1.x (Glimpse.Core.Extensibility / IExecutionTimer / IMessageBroker) has no .NET 8.0
    /// equivalent. This interface has been migrated to use plain <see cref="TimerResult"/> and
    /// <see cref="TimedActionResult{T}"/> stubs so the module compiles. For full diagnostics
    /// functionality consider replacing Glimpse with MiniProfiler.AspNetCore.Mvc.
    /// </summary>
    public interface IGlimpseService : IDependency {
        TimerResult Time(Action action);
        TimedActionResult<T> Time<T>(Func<T> action);

        TimerResult PublishTimedAction(Action action, string category, string eventName, string eventSubText = null);

        TimerResult PublishTimedAction<TMessage>(Action action, Func<TMessage> messageFactory, string category, string eventName, string eventSubText = null) where TMessage : class;

        TimerResult PublishTimedAction<TMessage>(Action action, Func<TimerResult, TMessage> messageFactory, string category, string eventName, string eventSubText = null) where TMessage : class;

        TimedActionResult<T> PublishTimedAction<T>(Func<T> action, string category, string eventName, string eventSubText = null, Func<T, bool> publishCondition = null);

        TimedActionResult<T> PublishTimedAction<T>(Func<T> action, string category, Func<T, string> eventNameFactory, Func<T, string> eventSubTextFactory = null, Func<T, bool> publishCondition = null);

        TimedActionResult<T> PublishTimedAction<T, TMessage>(Func<T> action, Func<T, TimerResult, TMessage> messageFactory, string category, string eventName, string eventSubText = null, Func<T, bool> publishCondition = null) where TMessage : class;

        TimedActionResult<T> PublishTimedAction<T, TMessage>(Func<T> action, Func<T, TimerResult, TMessage> messageFactory, string category, Func<T, string> eventNameFactory, Func<T, string> eventSubTextFactory = null, Func<T, bool> publishCondition = null) where TMessage : class;

        void PublishMessage<T>(T message) where T : class;
    }
}
