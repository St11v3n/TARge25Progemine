using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Controllers
{
    public class LoanController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
