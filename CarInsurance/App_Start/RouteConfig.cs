using System.Web.Mvc;
using System.Web.Routing;

namespace CarInsurance
{
    public class RouteConfig
    {
        // Sets up the URL pattern for the whole site. A request for
        // /Insuree/Admin is matched to the Admin action on InsureeController.
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
