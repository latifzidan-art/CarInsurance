using System.Web.Mvc;

namespace CarInsurance.Controllers
{
    // The landing page of the site
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}
