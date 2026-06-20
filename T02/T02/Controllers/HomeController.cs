using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using T02.Models;

namespace T02.Controllers
{
    public class HomeController (
        IHttpClientFactory _http, 
        IConfiguration _config) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        #region Registro Cliente
        [HttpGet]
        public IActionResult RegistroCliente()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegistroCliente(UsuarioModel model)
        {
            using var client = _http.CreateClient();  
            var url = _config["Valores:UrlAPI"] + "Home/RegistroClienteAPI";
            var response = client.PostAsJsonAsync(url, model).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Se registró correctamente.";
                TempData["TipoMensaje"] = "success";

                return RedirectToAction("Index", "Home");
            }

            TempData["Mensaje"] = "Cédula repetida, intente otra.";
            TempData["TipoMensaje"] = "danger";

            return RedirectToAction("RegistroCliente");
        }
        #endregion

        #region Registro Mascota
        [HttpGet]
        public IActionResult RegistroMascota()
        {
            var model = new MascotaModel
            {
                Clientes = ObtenerClientes()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult RegistroMascota(MascotaModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Clientes = ObtenerClientes();
                return View(model);
            }

            using var client = _http.CreateClient();
            var url = _config["Valores:UrlAPI"] + "Home/RegistroMascotaAPI";
            var response = client.PostAsJsonAsync(url, model).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Mascota registrada correctamente.";
                TempData["TipoMensaje"] = "success";

                return RedirectToAction("Consultar", "Home");
            }

            TempData["Mensaje"] = "No se pueden registrar más de 2 mascotas de la misma especie.";
            TempData["TipoMensaje"] = "danger";

            return RedirectToAction("RegistroMascota");
        }

        private List<SelectListItem> ObtenerClientes()
        {
            using var client = _http.CreateClient();
            
                var url = _config["Valores:UrlAPI"] + "Home/ConsultarClientesAPI";

                var clientes = client.GetFromJsonAsync<List<ClienteModel>>(url).Result;

                if (clientes == null)
                {
                    return new List<SelectListItem>();
                }

                return clientes.Select(x => new SelectListItem
                {
                    Value = x.IdCliente.ToString(),
                    Text = x.Nombre
                }).ToList();
            
        }
        #endregion

        #region Consultar
        [HttpGet]
        public IActionResult Consultar()
        {
            using var client = _http.CreateClient();
            var url = _config["Valores:UrlAPI"] + "Home/ConsultarMascotasAPI";

            var response = client.GetFromJsonAsync<List<ConsultaModel>>(url).Result;

            if(response == null)
            {
                response = new List<ConsultaModel>();
            }

            return View(response);
        }
        #endregion
    }
}
