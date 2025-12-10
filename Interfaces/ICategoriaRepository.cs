using PracticaFinal.Models;

namespace PracticaFinal.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(int id);
        Task<Categoria?> AddAsync(Categoria categoria);
        Task<Categoria?> UpdateAsync(int id, Categoria data);
        Task<bool> DeleteAsync(int id);
    }
}
