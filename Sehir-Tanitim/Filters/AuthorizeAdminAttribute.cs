using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Sehir_Tanitim.Models;

namespace Sehir_Tanitim.Filters
{
    public class AuthorizeAdminAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext.Session["UserId"] != null)
            {
                return httpContext.Session["UserRole"]?.ToString() == Roller.Yonetici;
            }
            return false;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
            {
                { "controller", "Account" },
                { "action", "Login" }
            });
        }
    }
}
