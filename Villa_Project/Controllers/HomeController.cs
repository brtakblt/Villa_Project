using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using Villa_Project.Models;

namespace Villa_Project.Controllers
{
    public class HomeController : Controller
    {
        HttpClient _client;

        public HomeController(HttpClient client)
        {
            _client = client;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Properties()
        {
            return View();
        }
        public IActionResult PropertyDetails()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }




    }
}
