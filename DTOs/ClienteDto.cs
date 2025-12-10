using System.Collections.Specialized;

namespace PracticaFinal.DTOs
{
    public class ClienteDto
    {
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Email { get; set; } = "";
        public int Telefono { get; set; }
        public string Contrasena { get; set; } = "";
    }
}
