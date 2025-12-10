using Microsoft.EntityFrameworkCore;
using PracticaFinal.Data;
using PracticaFinal.Interfaces;
using PracticaFinal.Models;

namespace PracticaFinal.Repositorios
{
    public class ServicioRepository : IServicioRepository
    {
        private readonly ApplicationDbContext _context;

        public ServicioRepository(ApplicationDbContext context  )
        {
            _context = context;
        }

        public async Task<IEnumerable<Servicio>> GetAllAsync() =>
            await _context.servicios.ToListAsync();

        public async Task<Servicio?> GetByIdAsync(int id) =>
            await _context.servicios.FindAsync(id);

        public async Task<Servicio?> AddAsync(Servicio servicio)
        {
            _context.servicios.Add(servicio);
            await _context.SaveChangesAsync();
            return servicio;
        }

        public async Task<Servicio?> UpdateAsync(int id, Servicio data)
        {
            var existing = await _context.servicios.FindAsync(id);
            if (existing == null) return null;

            existing.NombreServicio = data.NombreServicio;
            existing.Descripcion = data.Descripcion;
            existing.TiempoEstimado = data.TiempoEstimado;
            existing.ServicioCategorias = data.ServicioCategorias;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var servicio = await _context.servicios.FindAsync(id);
            if (servicio == null) return false;

            _context.servicios.Remove(servicio);
            await _context.SaveChangesAsync(); 
            return true;
        }
    }
}
