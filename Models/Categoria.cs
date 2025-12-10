using System.Text.Json.Serialization;

namespace PracticaFinal.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string NombreCategoria { get; set; } = "";

        [JsonIgnore]
        public ICollection<ServicioCategoria> ServicioCategorias { get; set; }
         = new List<ServicioCategoria>();
    }
}
