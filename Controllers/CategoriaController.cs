using Microsoft.AspNetCore.Mvc;
using PracticaFinal.DTOs;
using PracticaFinal.Models;
using PracticaFinal.Repositorios;
using PracticaFinal.Interfaces;

namespace PracticaFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaController(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        // GET api/categoria
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        // GET api/categoria/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            if (categoria == null) return NotFound();
            return Ok(categoria);
        }

        // POST api/categoria
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CategoriaDto dto)
        {
            var categoria = new Categoria
            {
                NombreCategoria = dto.NombreCategoria
            };

            var created = await _repository.AddAsync(categoria);
            return Ok(created);
        }

        // PUT api/categoria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoriaDto dto)
        {
            var data = new Categoria
            {
                NombreCategoria = dto.NombreCategoria
            };

            var updated = await _repository.UpdateAsync(id, data);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // DELETE api/categoria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
