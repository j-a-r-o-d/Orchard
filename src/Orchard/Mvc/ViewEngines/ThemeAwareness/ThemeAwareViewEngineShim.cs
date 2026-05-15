using System;
using System.Linq;
using Orchard.Environment;
using Microsoft.AspNetCore.Mvc;


namespace Orchard.Mvc.ViewEngines.ThemeAwareness {
    public class ThemeAwareViewEngineShim : IViewEngine, IShim {
        public ThemeAwareViewEngineShim() {
            OrchardHostContainerRegistry.RegisterShim(this);
        }

        public IOrchardHostContainer HostContainer { get; set; }

        public ViewEngineResult FindPartialView(ActionContext controllerContext, string partialViewName, bool isMainPage) {
            return Forward(
                controllerContext,
                dve => dve.FindPartialView(controllerContext, partialViewName, useCache, false /*useDeepPaths*/),
                EmptyViewEngineResult);
        }

        public ViewEngineResult FindView(ActionContext controllerContext, string viewName, bool isMainPage) {
            return Forward(
                controllerContext,
                dve => dve.FindView(controllerContext, viewName, masterName, useCache, false /*useDeepPaths*/),
                EmptyViewEngineResult);
        }

        public void ReleaseView(ActionContext controllerContext, IView view) {
            throw new NotImplementedException();
        }

        static TResult Forward<TResult>(ControllerContext controllerContext, Func<IThemeAwareViewEngine, TResult> forwardAction, Func<TResult> defaultAction) {
            var workContext = controllerContext.GetWorkContext();
            if (workContext != null) {
                var displayViewEngine = workContext.Resolve<IThemeAwareViewEngine>();
                if (displayViewEngine != null) {
                    return forwardAction(displayViewEngine);
                }
            }
            return defaultAction();
        }

        static ViewEngineResult EmptyViewEngineResult() {
            return new ViewEngineResult(Enumerable.Empty<string>());
        }
    }
}
