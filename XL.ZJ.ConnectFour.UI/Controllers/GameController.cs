using Microsoft.AspNetCore.Mvc;

namespace XL.ZJ.ConnectFour.UI.Controllers
{
    public class GameController : Controller
    {
        public IActionResult Index()
        {
            return View("ConnectFour");
        }

        public IActionResult ConnectFour()
        {
            return View();
        }
    }
}
