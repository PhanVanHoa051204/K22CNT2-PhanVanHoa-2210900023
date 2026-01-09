using Microsoft.AspNetCore.Mvc;

namespace WebNoiThat.Controllers
{
    public class InspirationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
