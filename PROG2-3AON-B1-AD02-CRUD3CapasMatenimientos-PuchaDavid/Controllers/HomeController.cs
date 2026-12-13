using Microsoft.AspNetCore.Mvc;
using PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Models;
using System.Diagnostics;

namespace PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
