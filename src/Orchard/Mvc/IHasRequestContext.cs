using Microsoft.AspNetCore.Routing;


namespace Orchard.Mvc {
    public interface IHasRequestContext {
        RequestContext RequestContext { get; }
    }
}