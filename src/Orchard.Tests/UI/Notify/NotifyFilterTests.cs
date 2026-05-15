using Moq;
using NUnit.Framework;
using Orchard.Tests.Stubs;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Routing;

using NUnit.Framework.Legacy;


namespace Orchard.Tests.UI.Notify {
    [TestFixture]
    public class NotifyFilterTests {
        private static ActionExecutedContext BuildContext() {
            var httpContext = new StubHttpContext();
            var routeData = new RouteData();

            var controllerContext = new ControllerContext(httpContext, routeData, new Mock<ControllerBase>().Object);
            var actionDescriptor = new Mock<ActionDescriptor>().Object;
            return new ActionExecutedContext(controllerContext, actionDescriptor, false/*cancelled*/, null/*exception*/);
        }
    }
}