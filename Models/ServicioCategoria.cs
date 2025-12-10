using System.Globalization;
using System.Text.Json.Serialization;

namespace PracticaFinal.Models
{
    public class ServicioCategoria
    {
        public int servicioId { get; set; }

        [JsonIgnore]
        public Servicio servicio { get; set; }
        public int categoriaId { get; set; }
        [JsonIgnore]
        public Categoria categoria { get; set; }
    }
}
