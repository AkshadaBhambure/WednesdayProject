using Microsoft.AspNetCore.Mvc;

namespace WednesdayProject.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
