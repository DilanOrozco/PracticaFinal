using Microsoft.AspNetCore.Mvc;
using PracticaFinal.DTOs;
using PracticaFinal.Models;
using PracticaFinal.Repositorios;
using PracticaFinal.Interfaces;

namespace PracticaFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicioController : Controller
    {
        public readonly IServicioRepository _repository;

        public ServicioController(IServicioRepository repositoy)
        {
            _repository = repositoy;
        }

        [HttpGet]

        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) =>
            Ok(await _repository.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ServicioDto Dto)
        {
            var Servicio = new Servicio
            {
                NombreServicio = Dto.NombreServicio,
                Descripcion = Dto.Detalle,
                Precio = Dto.Precio,
                TiempoEstimado = Dto.TiempoEstimado,
                ServicioCategorias = Dto.CategoriasIds.Select(cid => new ServicioCategoria
                {
                    categoriaId = cid
                }).ToList()
            };

            var created = await _repository.AddAsync(Servicio);
            return Ok(created);
        }

        [HttpPut ("{id}")]

        public async Task<IActionResult> Update(int id, [FromBody] ServicioDto Dto)
        {
            var update = new Servicio
            {
                NombreServicio = Dto.NombreServicio,
                Descripcion = Dto.Detalle,
                Precio = Dto.Precio,
                TiempoEstimado = Dto.TiempoEstimado,
                ServicioCategorias = (ICollection<ServicioCategoria>)Dto.CategoriasIds,
            };

            var updated = await _repository.UpdateAsync(id, update);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete ("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if(!deleted) return NotFound();
            return NoContent();
        }

    }
}
