using Microsoft.EntityFrameworkCore;
using PracticaFinal.Data;
using PracticaFinal.Interfaces;
using PracticaFinal.Models;

namespace PracticaFinal.Repositorios
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Clientes>> GetAllAsync() =>
            await _context.clientes.ToListAsync();

        public async Task<Clientes?> GetByIdAsync(int id) =>
            await _context.clientes.FindAsync(id);

        public async Task<Clientes?> AddAsync(Clientes cliente)
        {
            _context.clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return (cliente);
        }

        public async Task<Clientes?> UpdateAsync(int id, Clientes data)
        {
            var existing = await _context.clientes.FindAsync(id);

            if (existing == null) return null;

            existing.Nombre = data.Nombre;
            existing.Apellido = data.Apellido;
            existing.email = data.email;
            existing.telefono = data.telefono;
            existing.contrasena = data.contrasena;

            await _context.SaveChangesAsync();

            return (existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cliente = await _context.clientes.FindAsync(id);
            if (cliente == null) return false;

            _context.clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return true;
        }


            


    }

       
}
