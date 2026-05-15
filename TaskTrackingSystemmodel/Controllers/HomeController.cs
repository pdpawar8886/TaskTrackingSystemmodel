using Microsoft.AspNetCore.Mvc;

namespace TaskTrackingSystemmodel.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
