using System.Collections.Generic;
using Orchard.Mvc.Routes;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Routing;


namespace Orchard.Core.Feeds.Rss {
    public class Routes : IRouteProvider {
        public void GetRoutes(ICollection<RouteDescriptor> routes) {
            var routeDescriptor = new RouteDescriptor {
                Priority = -5,
                Route = new Route(
                    "rss",
                    new RouteValueDictionary {
                        {"area", "Feeds"},
                        {"controller", "Feed"},
                        {"action", "Index"},
                        {"format", "rss"},
                    },
                    new RouteValueDictionary(),
                    new RouteValueDictionary {
                        {"area", "Feeds"}
                    },
                    new MvcRouteHandler())
            };

            routes.Add(routeDescriptor);
        }
    }
}