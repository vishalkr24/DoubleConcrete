using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class CalanderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
