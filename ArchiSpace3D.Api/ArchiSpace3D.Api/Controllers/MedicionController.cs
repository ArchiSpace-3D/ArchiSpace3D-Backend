using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class MedicionController : ArchiControllerBase
    {
        private readonly medicionServiceImpl _service;
        private readonly proyectoServiceImpl _proyectoService;

        public MedicionController(medicionServiceImpl service, proyectoServiceImpl proyectoService)
        {
            _service = service;
            _proyectoService = proyectoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ids = await ObtenerIdsProyectosUsuarioAsync(_proyectoService);
            var todas = await _service.GetAllAsync();
            return Ok(todas.Where(m => ids.Contains(m.Idproyecto)));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var medicion = await _service.GetByIdAsync(id);
            if (medicion is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, medicion.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(medicion);
        }

        [HttpGet("proyecto/{idProyecto}")]
        public async Task<IActionResult> GetByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(await _service.GetByProyectoAsync(idProyecto));
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Medicion medicion)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, medicion.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var creada = await _service.CreateAsync(medicion);
            return CreatedAtAction(nameof(GetById), new { id = creada.Idmedicion }, creada);
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var medicion = await _service.GetByIdAsync(id);
            if (medicion is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, medicion.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _service.DeleteAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
