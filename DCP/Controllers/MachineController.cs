using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class MachineController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
