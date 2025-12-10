using Microsoft.AspNetCore.Mvc;
using PracticaFinal.DTOs;
using PracticaFinal.Interfaces;
using PracticaFinal.Models;

namespace PracticaFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : Controller
    {
        private readonly IClienteRepository _repository;

        public ClientesController(IClienteRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id) =>
            Ok(await _repository.GetByIdAsync(id));

        [HttpPost]

        public async Task<IActionResult> Add([FromBody] ClienteDto Dto)
        {
            var clienteDto = new Clientes
            {
                Nombre = Dto.Nombre,
                Apellido = Dto.Apellido,
                email = Dto.Email,
                telefono = Dto.Telefono,
                contrasena = Dto.Contrasena,
            };

            var created = await _repository.AddAsync(clienteDto);
            return Ok(created);
        }

        [HttpPut ("{id}")]

        public async Task<IActionResult> Update(int id, [FromBody] ClienteDto Dto)
        {
            var update = new Clientes
            {
                Nombre = Dto.Nombre,
                Apellido = Dto.Apellido,
                email = Dto.Email,
                telefono = Dto.Telefono,
                contrasena = Dto.Contrasena
            };

            var updated = await _repository.UpdateAsync(id, update);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete ("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

    }
}
