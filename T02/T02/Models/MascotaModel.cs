using Microsoft.AspNetCore.Mvc.Rendering;

namespace T02.Models
{
    public class MascotaModel
    {
        public string Nombre { get; set; } = string.Empty;

        public string Especie { get; set; } = string.Empty;

        public string Raza { get; set; } = string.Empty;

        public decimal Peso { get; set; }

        public long? IdCliente { get; set; }

        public List<SelectListItem> Clientes { get; set; } = new List<SelectListItem>();

    }
}