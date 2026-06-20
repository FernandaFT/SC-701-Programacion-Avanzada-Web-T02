using System.ComponentModel.DataAnnotations;

namespace T02_API.Models
{
    public class UsuarioModel
    {
        [Required]
        public string Cedula { get; set; } = string.Empty;

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Correo { get; set; } = string.Empty;
    }
}
