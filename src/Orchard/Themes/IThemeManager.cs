using Orchard.Environment.Extensions.Models;
using Microsoft.AspNetCore.Http;


namespace Orchard.Themes {
    public interface IThemeManager : IDependency {
        ExtensionDescriptor GetRequestTheme(HttpContext requestContext);
    }
}
