using System.Collections.Specialized;
using System.Globalization;
using System.Text.Json.Serialization;

namespace PracticaFinal.Models
{
    public class Servicio
    {
        public int Id { get; set; } 
        public string NombreServicio { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public double Precio { get; set; }
        public int TiempoEstimado { get; set; }

        [JsonIgnore]
        public ICollection<ServicioCategoria> ServicioCategorias { get; set; }

    }
}
