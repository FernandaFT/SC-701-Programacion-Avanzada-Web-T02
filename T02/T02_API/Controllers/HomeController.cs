using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Runtime.InteropServices;
using T02.Models;
using T02_API.Models;

namespace T02_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController(IConfiguration _config) : ControllerBase
    {
        [HttpPost("RegistroClienteAPI")]
        public IActionResult RegistroClienteAPI(UsuarioModel model)
        {
            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);
            
            var parameters = new DynamicParameters();
                parameters.Add("@Cedula", model.Cedula);
                parameters.Add("@Nombre", model.Nombre);
                parameters.Add("@Correo", model.Correo);

            var response = context.ExecuteScalar<int>("spRegistrarCliente",parameters);

            if (response == 1)
                return Ok(response);

            return BadRequest("Cédula repetida, intente otra.");
        }

        [HttpPost("RegistroMascotaAPI")]
        public IActionResult RegistroMascotaAPI(MascotaModel model)
        {
            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var parameters = new DynamicParameters();
            parameters.Add("@Nombre", model.Nombre);
            parameters.Add("@Especie", model.Especie);
            parameters.Add("@Raza", model.Raza);
            parameters.Add("@Peso", model.Peso);
            parameters.Add("@IdCliente", model.IdCliente);

            var response = context.ExecuteScalar<int>("spRegistrarMascota", parameters);

            if (response == 1)
                return Ok(response);

            return BadRequest("No se pueden registrar más de 2 mascotas de la misma especie.");
        }

        [HttpGet("ConsultarClientesAPI")]
        public IActionResult ConsultarClientesAPI()
        {
            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var response = context.Query<ClienteModel>(
                "spConsultarClientes",
                commandType: System.Data.CommandType.StoredProcedure
            ).ToList();

            return Ok(response);
        }

        [HttpGet("ConsultarMascotasAPI")]
        public IActionResult ConsultarMascotasAPI()
        {
            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var response = context.Query<ConsultaModel>(
                "spConsultarMascotas",
                commandType: System.Data.CommandType.StoredProcedure
            ).ToList();

            return Ok(response);
        }

    }
}
