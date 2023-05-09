using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class InvocingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
