// Microsoft.Scripting.Hosting (DLR host shipped with IronRuby) is not compatible with
// .NET 8.0. ObjectOperations has been replaced with System.Func<object, object> to allow
// the project to compile while awaiting a full replacement.

using System;

namespace Orchard.Scripting.Dlr.Services {
    public interface IScriptingManager : IDependency {
        dynamic GetVariable(string name);
        void SetVariable(string name, object value);
        dynamic ExecuteExpression(string expression);
        void ExecuteFile(string fileName);
        dynamic ExecuteOperation(Func<object, object> invoke);
    }
}
