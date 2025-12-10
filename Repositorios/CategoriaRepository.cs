using Microsoft.EntityFrameworkCore;
using PracticaFinal.Data;
using PracticaFinal.Interfaces;
using PracticaFinal.Models;

namespace PracticaFinal.Repositorios
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoriaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync() =>
           await _context.categorias.ToListAsync();

        public async Task<Categoria?> GetByIdAsync(int id) =>
            await _context.categorias.FindAsync(id);

        public async Task<Categoria?> AddAsync(Categoria categoria)
        {
            _context.categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<Categoria?> UpdateAsync(int id, Categoria data)
        {
            var existing = await _context.categorias.FindAsync(id);
            if (existing == null) return null;

            existing.NombreCategoria = data.NombreCategoria;
            existing.ServicioCategorias = data.ServicioCategorias;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _context.categorias.FindAsync(id);
            if (categoria == null) return false;

            _context.categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
