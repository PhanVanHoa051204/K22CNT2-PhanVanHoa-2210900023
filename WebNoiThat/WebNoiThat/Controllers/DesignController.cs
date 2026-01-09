using Microsoft.AspNetCore.Mvc;

namespace WebNoiThat.Controllers
{
    public class DesignController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
