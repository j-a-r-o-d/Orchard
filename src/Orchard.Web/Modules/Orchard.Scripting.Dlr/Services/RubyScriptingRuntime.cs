// IronRuby (1.1.3) and its DLR host (Microsoft.Scripting.Hosting) are not compatible
// with .NET 8.0. IronRuby has never been ported to .NET Core/.NET 5+/.NET 8 and no
// compatible NuGet release exists as of .NET 8.0.
//
// UPGRADE PATH:
//   - Replace IronRuby with a .NET 8.0-compatible scripting engine such as:
//       * Microsoft.CodeAnalysis.CSharp.Scripting  (Roslyn C# scripting, same ecosystem)
//       * NLua + KeraLua                           (Lua scripting, actively maintained)
//       * Jint                                     (JavaScript engine, net6+/net8 ready)
//   - If Ruby syntax is strictly required, investigate IronRuby forks targeting .NET 6+
//     (e.g. https://github.com/Soltys/IronRuby) and validate compatibility before use.

using System;

namespace Orchard.Scripting.Dlr.Services {
    public class RubyScriptingRuntime : IScriptingRuntime {

        public RubyScriptingRuntime() {
            // IronRuby is not supported on .NET 8.0.
            // Replace this implementation with a .NET 8.0-compatible scripting engine.
        }

        public object CreateScope() {
            throw new NotSupportedException(
                "IronRuby is not supported on .NET 8.0. " +
                "Replace with a compatible scripting engine (e.g. Jint, NLua, or Roslyn Scripting).");
        }

        public dynamic ExecuteExpression(string expression, object scope) {
            throw new NotSupportedException(
                "IronRuby is not supported on .NET 8.0. " +
                "Replace with a compatible scripting engine (e.g. Jint, NLua, or Roslyn Scripting).");
        }

        public void ExecuteFile(string fileName, object scope) {
            throw new NotSupportedException(
                "IronRuby is not supported on .NET 8.0. " +
                "Replace with a compatible scripting engine (e.g. Jint, NLua, or Roslyn Scripting).");
        }
    }
}
