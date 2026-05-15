// IronRuby (1.1.3) and Microsoft.Scripting.Hosting are not compatible with .NET 8.0.
// References to IronRuby.Builtins.MutableString have been replaced with a plain
// ToString() fallback so the project compiles. The Ruby-specific script logic (ExecBlock /
// ExecContext class definitions) is preserved verbatim — it will execute correctly once
// the IScriptingRuntime is wired to a .NET 8.0-compatible Ruby or generic scripting engine.

using System.Collections.Generic;
using System.Linq;
using Orchard.Caching;

namespace Orchard.Scripting.Dlr.Services {
    public class RubyScriptExpressionEvaluator : IScriptExpressionEvaluator {
        private readonly IScriptingManager _scriptingManager;
        private readonly ICacheManager _cacheManager;

        public RubyScriptExpressionEvaluator(IScriptingManager scriptingManager, ICacheManager cacheManager) {
            _scriptingManager = scriptingManager;
            _cacheManager = cacheManager;
        }

        public object Evaluate(string expression, IEnumerable<IGlobalMethodProvider> providers) {
            object execContextType = _cacheManager.Get("---", true, ctx => (object)_scriptingManager.ExecuteExpression(@"
class ExecBlock
    def initialize(callbacks)
        @callbacks = callbacks
    end
    def method_missing(name, *args, &block)
        @callbacks.send(name, args, &block);
    end
end
class ExecContext
    class << self
        def alloc(thing)
            instance_eval 'self.new {' + thing + '}'
        end
    end
    def initialize(&block)
        @block = block
    end
    def evaluate(callbacks)
      ExecBlock.new(callbacks).instance_eval(&@block)
    end
end
ExecContext
                                        "));
            var ops = _cacheManager.Get("----", true, ctx => (object)_scriptingManager.ExecuteOperation(x => x));
            dynamic opsHandle = ops;
            object execContext = _cacheManager.Get(expression, ctx => (object)opsHandle.InvokeMember(execContextType, "alloc", expression));
            dynamic result = opsHandle.InvokeMember(execContext, "evaluate", new CallbackApi(this, providers));
            return ConvertScriptValue(result);
        }

        private object ConvertScriptValue(object result) {
            // IronRuby.Builtins.MutableString is not available on .NET 8.0.
            // String results from any scripting engine are handled via ToString().
            if (result != null && result.GetType().FullName == "IronRuby.Builtins.MutableString")
                return result.ToString();
            if (result is string)
                return result;
            return result;
        }

        public class CallbackApi {
            private readonly RubyScriptExpressionEvaluator _ruleManager;
            private readonly IEnumerable<IGlobalMethodProvider> _providers;

            public CallbackApi(RubyScriptExpressionEvaluator ruleManager, IEnumerable<IGlobalMethodProvider> providers) {
                _ruleManager = ruleManager;
                _providers = providers;
            }

            public object send(string name, IList<object> args) {
                return _ruleManager.Evaluate(_providers, name, args);
            }
        }

        private object Evaluate(IEnumerable<IGlobalMethodProvider> providers, string name, IEnumerable<object> args) {
            var ruleContext = new GlobalMethodContext {
                FunctionName = name,
                Arguments = args.Select(v => ConvertScriptValue(v)).ToArray()
            };

            foreach (var ruleProvider in providers) {
                ruleProvider.Process(ruleContext);
            }

            return ruleContext.Result;
        }
    }
}
