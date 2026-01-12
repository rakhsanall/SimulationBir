using Microsoft.AspNetCore.Mvc;

namespace Simulyasiya1MPA101.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
