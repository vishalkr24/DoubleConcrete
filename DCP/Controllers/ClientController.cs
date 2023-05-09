using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class ClientController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
