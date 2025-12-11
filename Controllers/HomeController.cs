using System.Diagnostics;
//using Day_3___Authentication.Models;
using Microsoft.AspNetCore.Mvc;

namespace Day_3___Authentication.Controllers
{
    public class HomeController : Controller    {
        

        public IActionResult Index()
        {
            return View();
        }

    }
}
