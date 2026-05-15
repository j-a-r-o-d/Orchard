using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Orchard.Security;
using Microsoft.AspNetCore.Mvc;


namespace Orchard.Users.Services {
    public class DefaultUserManagementActionsProvider : IUserManagementActionsProvider {
        public IEnumerable<Func<HtmlHelper, MvcHtmlString>> UserActionLinks(IUser user) {
            yield break;
        }
    }
}