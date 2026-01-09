using Microsoft.AspNetCore.Mvc;

namespace WebNoiThat.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
