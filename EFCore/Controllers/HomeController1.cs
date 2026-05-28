using Microsoft.AspNetCore.Mvc;

namespace EFCore.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
