using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Routing;


namespace Orchard.WebApi.Extensions {
    public static class RouteExtension {
        public static string GetAreaName(this IRouter route){
            var castRoute = route as Route;
            if (castRoute != null && castRoute.DataTokens != null) {
                return castRoute.DataTokens["area"] as string;
            }

            return null;
        }

        public static string GetAreaName(this RouteData routeData) {
            object area;
            if (routeData.Values.TryGetValue("area", out area)) {
                return area as string;
            }

            if (routeData.DataTokens.TryGetValue("area", out area)) {
                return area as string;
            }

            return null;
        }
    }
}
