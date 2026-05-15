using Orchard.Themes;
using Microsoft.AspNetCore.Mvc;


namespace Orchard.Core.Common.Controllers {
    [Themed]
    public class ErrorController : Controller {

        public ActionResult NotFound(string url) {
            return HttpNotFound();
        }
    }
}