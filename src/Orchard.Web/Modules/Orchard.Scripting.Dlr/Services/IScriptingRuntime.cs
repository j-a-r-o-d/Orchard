// Microsoft.Scripting.Hosting (DLR host shipped with IronRuby) is not compatible with
// .NET 8.0. ScriptScope, ScriptEngine, and related DLR types have been replaced with
// plain System.Object to allow the project to compile while awaiting a full replacement.

namespace Orchard.Scripting.Dlr.Services {
    public interface IScriptingRuntime : ISingletonDependency {
        /// <summary>Returns an opaque script scope object. Concrete type depends on the chosen scripting engine.</summary>
        object CreateScope();
        dynamic ExecuteExpression(string expression, object scope);
        void ExecuteFile(string fileName, object scope);
    }
}
