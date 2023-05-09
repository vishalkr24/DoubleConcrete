using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class ClaimController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
