using System.Collections.Generic;
using Orchard.Environment.Extensions.Models;
using Orchard.Events;
using Microsoft.AspNetCore.Routing;


namespace Orchard.Packaging.Events {
    public interface IExtensionDisplayEventHandler : IEventHandler {
        /// <summary>
        /// Called before an extension is displayed
        /// </summary>
        IEnumerable<string> Displaying(ExtensionDescriptor extensionDescriptor, RequestContext requestContext);
    }
}