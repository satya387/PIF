using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ARC.PIForm.Web.ActionFilters
{
    public class ValidateCanidatePIFormAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpSessionStateBase session = filterContext.HttpContext.Session;
            Controller controller = filterContext.Controller as Controller;
            if (controller != null)
            {
                if (session == null)
                {
                    filterContext.Result =
                           new RedirectToRouteResult(
                               new RouteValueDictionary { { "controller", "Home" }, { "action", "SessionExpired" } });
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}