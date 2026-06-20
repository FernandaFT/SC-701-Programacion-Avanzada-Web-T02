using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using T02.Models;

namespace T02.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult RegistroCliente()
        {
            return View();
        }

        public IActionResult RegistroMascota()
        {
            return View();
        }

        public IActionResult Consultar()
        {
            return View();
        }
    }
}
