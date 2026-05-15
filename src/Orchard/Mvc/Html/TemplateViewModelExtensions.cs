using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Orchard.ContentManagement.ViewModels;
using Orchard.UI;
using Microsoft.AspNetCore.Mvc;


namespace Orchard.Mvc.Html {
    public static class TemplateViewModelExtensions {
        public static void RenderTemplates(this IHtmlHelper html, IEnumerable<TemplateViewModel> templates) {
            if (templates == null)
                return;

            foreach (var template in templates.OrderByDescending(t => t.Position, new FlatPositionComparer())) {
                html.RenderTemplates(template);
            }
        }

        public static void RenderTemplates(this IHtmlHelper html, TemplateViewModel template) {
            if (template.WasUsed)
                return;

            template.WasUsed = true;

            var templateInfo = html.ViewContext.ViewData.TemplateInfo;
            var htmlFieldPrefix = templateInfo.HtmlFieldPrefix;
            try {
                templateInfo.HtmlFieldPrefix = templateInfo.GetFullHtmlFieldName(template.Prefix);
                html.RenderPartialAsync(template.TemplateName, template.Model).GetAwaiter().GetResult();
            }
            finally {
                templateInfo.HtmlFieldPrefix = htmlFieldPrefix;
            }
        }
    }
}
