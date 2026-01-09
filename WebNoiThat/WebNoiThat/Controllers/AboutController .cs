using Microsoft.AspNetCore.Mvc;

namespace WebNoiThat.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
