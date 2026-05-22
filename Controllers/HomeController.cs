using Microsoft.AspNetCore.Mvc;

namespace Bibliotec_MVC.Controllers
{
    [Route("[controller]")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}