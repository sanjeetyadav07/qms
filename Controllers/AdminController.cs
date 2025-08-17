using Microsoft.AspNetCore.Mvc;

namespace qms.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
