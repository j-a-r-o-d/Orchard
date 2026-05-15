using System;
using System.Collections.Generic;
using System.Diagnostics;
using Orchard.Glimpse.Interceptors;
using Orchard.Glimpse.Models;
using Orchard.Localization;
using ILogger = Orchard.Logging.ILogger;
using NullLogger = Orchard.Logging.NullLogger;

// Glimpse 1.x (Glimpse.Core.Framework / GlimpseRuntime / IExecutionTimer / IMessageBroker)
// has no .NET 8.0 equivalent. The service now uses System.Diagnostics.Stopwatch for timing
// and a no-op message broker. For full diagnostics consider MiniProfiler.AspNetCore.Mvc.

namespace Orchard.Glimpse.Services {
    public class DefaultGlimpseService : IGlimpseService {
        private readonly IEnumerable<IGlimpseMessageInterceptor> _messageInterceptors;

        public DefaultGlimpseService(IEnumerable<IGlimpseMessageInterceptor> messageInterceptors) {
            _messageInterceptors = messageInterceptors;
            Logger = NullLogger.Instance;
            T = NullLocalizer.Instance;
        }

        public ILogger Logger { get; set; }
        public Localizer T { get; private set; }

        public TimerResult Time(Action action) {
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            return new TimerResult { Duration = sw.Elapsed };
        }

        public TimedActionResult<T> Time<T>(Func<T> action) {
            var sw = Stopwatch.StartNew();
            var result = action();
            sw.Stop();
            return new TimedActionResult<T> {
                ActionResult = result,
                TimerResult = new TimerResult { Duration = sw.Elapsed }
            };
        }

        public TimerResult PublishTimedAction(Action action, string category, string eventName, string eventSubText = null) {
            return Time(action);
        }

        public TimerResult PublishTimedAction<TMessage>(Action action, Func<TMessage> messageFactory, string category, string eventName, string eventSubText = null) where TMessage : class {
            var timedResult = PublishTimedAction(action, category, eventName, eventSubText);
            PublishMessage(messageFactory());
            return timedResult;
        }

        public TimerResult PublishTimedAction<TMessage>(Action action, Func<TimerResult, TMessage> messageFactory, string category, string eventName, string eventSubText = null) where TMessage : class {
            var timedResult = PublishTimedAction(action, category, eventName, eventSubText);
            PublishMessage(messageFactory(timedResult));
            return timedResult;
        }

        public TimedActionResult<T> PublishTimedAction<T>(Func<T> action, string category, string eventName, string eventSubText = null, Func<T, bool> publishCondition = null) {
            return Time(action);
        }

        public TimedActionResult<T> PublishTimedAction<T>(Func<T> action, string category, Func<T, string> eventNameFactory, Func<T, string> eventSubTextFactory = null, Func<T, bool> publishCondition = null) {
            return Time(action);
        }

        public TimedActionResult<T> PublishTimedAction<T, TMessage>(Func<T> action, Func<T, TimerResult, TMessage> messageFactory, string category, string eventName, string eventSubText = null, Func<T, bool> publishCondition = null) where TMessage : class {
            var actionResult = Time(action);
            if (publishCondition == null || publishCondition(actionResult.ActionResult)) {
                PublishMessage(messageFactory(actionResult.ActionResult, actionResult.TimerResult));
            }
            return actionResult;
        }

        public TimedActionResult<T> PublishTimedAction<T, TMessage>(Func<T> action, Func<T, TimerResult, TMessage> messageFactory, string category, Func<T, string> eventNameFactory, Func<T, string> eventSubTextFactory = null, Func<T, bool> publishCondition = null) where TMessage : class {
            var actionResult = Time(action);
            if (publishCondition == null || publishCondition(actionResult.ActionResult)) {
                PublishMessage(messageFactory(actionResult.ActionResult, actionResult.TimerResult));
            }
            return actionResult;
        }

        public void PublishMessage<T>(T message) where T : class {
            _messageInterceptors.Invoke(i => i.MessageReceived(message), Logger);
        }
    }
}
