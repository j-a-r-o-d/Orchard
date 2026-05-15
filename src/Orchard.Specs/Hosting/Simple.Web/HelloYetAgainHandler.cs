using Microsoft.AspNetCore.Routing;

using Microsoft.AspNetCore.Http;

using System.Threading.Tasks;


namespace Orchard.Specs.Hosting.Orchard.Web
{
    public class HelloYetAgainHandler     {
RequestDelegate _next = null;        public IHttpHandler GetHttpHandler(RequestContext requestContext)
        {
            return this;
        }
public asyncTask Invoke(HttpContext context)
        {
            context.Response.Write("Hello yet again");
        }

        public bool IsReusable { get { return false; } }
publicHelloYetAgainHandler(RequestDelegatenext){}    }
}