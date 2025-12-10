using PracticaFinal.Models;

namespace PracticaFinal.DTOs
{
    public class ServicioDto
    {
        public string NombreServicio { get; set; } = "";
        public string Detalle { get; set; } = "";
        public double Precio { get; set; }
        public int TiempoEstimado { get; set; }

        public List<int> CategoriasIds { get; set; }
    }
}
