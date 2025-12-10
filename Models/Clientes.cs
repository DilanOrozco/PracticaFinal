using System.Globalization;

namespace PracticaFinal.Models
{
    public class Clientes
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public int telefono { get; set; }
        public string email { get; set; } = "";
        public string contrasena { get; set; } = "";

    }
}
