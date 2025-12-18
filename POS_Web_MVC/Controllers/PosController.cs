using Microsoft.AspNetCore.Mvc;

namespace POS_Web_MVC.Controllers
{
    public class PosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
