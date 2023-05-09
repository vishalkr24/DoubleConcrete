using Microsoft.AspNetCore.Mvc;

namespace DCP.Controllers
{
    public class UserMasterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
