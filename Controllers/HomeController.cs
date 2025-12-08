using Microsoft.AspNetCore.Mvc;

namespace efCoreApp1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
