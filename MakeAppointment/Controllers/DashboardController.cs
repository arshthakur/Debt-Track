using Microsoft.AspNetCore.Mvc;

namespace MakeAppointment.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult UserDashboard()
        {
            return View();
        }

    }
}
