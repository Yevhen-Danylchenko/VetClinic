using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using VetClinic.Models;

namespace VetClinic.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Privacy() => View();
    }
}
