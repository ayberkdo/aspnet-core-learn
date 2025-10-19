using Microsoft.AspNetCore.Mvc;

namespace aspnet_test321.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
