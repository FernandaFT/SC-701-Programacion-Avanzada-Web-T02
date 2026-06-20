
using System.ComponentModel.DataAnnotations;

namespace T02.Models
{
    public class UsuarioModel
    {

        public string Cedula { get; set; } = string.Empty;

        public string Nombre {  get; set; } = string.Empty;

        public string Correo {  get; set; } = string.Empty;
    }
}
