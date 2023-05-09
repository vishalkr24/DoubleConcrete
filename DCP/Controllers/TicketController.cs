using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class TicketController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
