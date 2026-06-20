

using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace T02.Models
{
    public class MascotaModel
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Especie { get; set; } = string.Empty;

        [Required]
        public string Raza { get; set; } = string.Empty;

        [Required]
        public decimal Peso { get; set; }

        public int? IdCliente { get; set; }

        public List<SelectListItem> Clientes { get; set; } = new List<SelectListItem>();

    }
}
