using System.Web.Mvc;

namespace NEO_Tecnologias_Monolith.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ManageIncident()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
    }
}