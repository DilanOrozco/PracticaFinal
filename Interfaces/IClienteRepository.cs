using PracticaFinal.Models;

namespace PracticaFinal.Interfaces
{
    public interface IClienteRepository
    {
        Task<IEnumerable<Clientes>> GetAllAsync();
        Task<Clientes?> GetByIdAsync(int id);
        Task<Clientes> AddAsync(Clientes cliente);
        Task<Clientes?> UpdateAsync(int id, Clientes cliente);
        Task<bool> DeleteAsync(int id);
    }
}
