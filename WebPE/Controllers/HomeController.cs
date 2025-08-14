using Microsoft.AspNetCore.Mvc;

namespace WebPE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
