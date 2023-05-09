using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class ContractController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
