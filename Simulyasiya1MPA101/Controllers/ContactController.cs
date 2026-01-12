using Microsoft.AspNetCore.Mvc;

namespace Simulyasiya1MPA101.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
