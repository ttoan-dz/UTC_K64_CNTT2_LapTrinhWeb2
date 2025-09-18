using Microsoft.AspNetCore.Mvc;

namespace baithuchanh.Controllers
{
    public class Mynew : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Sample() { 
            return View();
        }
    }
}
