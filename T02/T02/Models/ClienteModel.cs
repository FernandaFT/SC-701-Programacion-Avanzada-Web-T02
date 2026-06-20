namespace T02.Models
{
    public class ClienteModel
    {
        public long IdCliente { get; set; }

        public string Cedula { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;
    }
}