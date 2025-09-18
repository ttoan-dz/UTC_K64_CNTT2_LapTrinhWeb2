using Microsoft.AspNetCore.Mvc;

namespace baithuchanh.Controllers
{
    public class Thuchanh : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Event()
        {
            return View();
        }
    }
}
