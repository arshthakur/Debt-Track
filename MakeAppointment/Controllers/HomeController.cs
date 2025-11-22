using System.Data;
using System.Diagnostics;
using MakeAppointment.Models;
using MakeAppointment_DAL.Models;
using MakeAppointment_DAL.Services;

using Microsoft.AspNetCore.Mvc;

namespace MakeAppointment.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserServices userServices;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            userServices = new UserServices(configuration);
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Login(User user)
        {
            // Temporary Example (Replace with real DB logic)
            bool isValid = (user.userName == "admin" && user.password == "a");

            if (isValid)
            {
                

                return Json(new { status = true, url = Url.Action("UserDashboard", "Dashboard") });
            }

            return Json(new { status = false });
        }



        //[HttpPost]
        //public IActionResult Login(User user)
        //{
        //    //HttpContext.Session.Clear();
        //    var auth = userServices.LoginCredentials(user);
        //    var x = auth;

        //    if (x.role == 1 && x.userName == user.userName && x.password == user.password)
        //    {
        //        return HandleUserLogin(x, "User");
        //    }
        //    //Admin
        //    else if (x.role == 2 && x.userName == user.userName && x.password == user.password)
        //    {
        //        return HandleAdminLogin(x, "Manager");
        //    }

        //    else if (x.role == 3 && x.userName == user.userName && x.password == user.password)
        //    {
        //        return HandleAdminLogin(x, "Admin");
        //    }

        //    if (user.userName != null)
        //    {
        //        return Json(new { status = false, message = "Check UserName and Password " });

        //    }
        //    else
        //    {
        //        return Json(new { status = false, message = "Invalid Role!" });
        //    }
        //}


        private JsonResult HandleAdminLogin(User user, String Role)
        {

            var admin = new User();
            //SuperAdmin


            if (Role == "Admin")
            {
                admin = userServices.HandleLogin(user.userId);
                SetAdminSession(admin);
                return Json(new { status = true, url = Url.Action("SuperAdminDashboard", "Dashboard") });
            }
            //Owner


            if (Role == "Manager")
            {
                admin = userServices.HandleLogin(user.userId);
                SetManagerSession(admin);
                return Json(new { status = true, url = Url.Action("Dashboard", "Home") });
            }
            //Support


            //if (Role == "Support")
            //{
            //    admin = userservice.SupportLogin(user.userName);
            //    SetSupportSession(admin);
            //    return Json(new { status = true, url = Url.Action("taskManager", "support") });
            //}



            //if (Role == "Admin")
            //{
            //    admin = userservice.AdminLogin(users.NewUserId);
            //    SetAdminSession(admin);
            //    return Json(new { status = true, url = Url.Action("NewDashboard", "Dashboard") });

            //    //return Json(new { status = true, url = Url.Action("ManagerDashboard", "Dashboard") });
            //}



            return Json(new { status = false, message = "Invalid credentials or you are not a registered Admin, Sign Up to use this service" });
        }

        private JsonResult HandleUserLogin(User user, string Role)
        {
            var admin = new User();

            admin = userServices.HandleLogin(user.userId);
            SetUserSession(admin);
            return Json(new { status = true, url = Url.Action("Dashboard", "Home") });
        }










        private void SetAdminSession(User user)
        {
            HttpContext.Session.SetString("UserId", Convert.ToString(user.userId));
            HttpContext.Session.SetString("UserName", user.userName);
            HttpContext.Session.SetString("Role", "Support");
            //HttpContext.Session.SetString("Company", user.companyName);
            //HttpContext.Session.SetString("name", user.companyName);
        }
        private void SetManagerSession(User user)
        {
            HttpContext.Session.SetString("UserId", Convert.ToString(user.userId));
            HttpContext.Session.SetString("UserName", user.userName);
            HttpContext.Session.SetString("Role", "Owner");
            //HttpContext.Session.SetString("CompanyID", Convert.ToString(user.CompanyID));
            //HttpContext.Session.SetString("Company", user.companyName);
            //HttpContext.Session.SetString("name", user.companyName);
        }







        private void SetUserSession(User user)
        {
            HttpContext.Session.SetString("UserId", user.userId.ToString());
            HttpContext.Session.SetString("UserName", user.userName);
            HttpContext.Session.SetString("Role", "User");
        }






        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Logout()
        {

            
           
            return View("Index");
        }
        public IActionResult Dashboard()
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
