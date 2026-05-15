// Microsoft.Scripting.Hosting (DLR host shipped with IronRuby) is not compatible with
// .NET 8.0. ScriptScope and ObjectOperations references have been removed; the scope and
// operations are now held as plain System.Object.

using System;

namespace Orchard.Scripting.Dlr.Services {
    public class ScriptingManager : IScriptingManager {
        private readonly IScriptingRuntime _scriptingRuntime;
        private readonly Lazy<object> _scope;

        public ScriptingManager(IScriptingRuntime scriptingRuntime) {
            _scriptingRuntime = scriptingRuntime;
            _scope = new Lazy<object>(() => _scriptingRuntime.CreateScope());
        }

        public dynamic GetVariable(string name) {
            dynamic scope = _scope.Value;
            return scope.GetVariable(name);
        }

        public void SetVariable(string name, object value) {
            dynamic scope = _scope.Value;
            scope.SetVariable(name, value);
        }

        public dynamic ExecuteExpression(string expression) {
            return _scriptingRuntime.ExecuteExpression(expression, _scope.Value);
        }

        public dynamic ExecuteOperation(Func<object, object> invoke) {
            dynamic scope = _scope.Value;
            return invoke(scope.Engine.Operations);
        }

        public void ExecuteFile(string fileName) {
            _scriptingRuntime.ExecuteFile(fileName, _scope.Value);
        }
    }
}
