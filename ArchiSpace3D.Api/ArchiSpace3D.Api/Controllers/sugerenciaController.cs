using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class SugerenciaController : ArchiControllerBase
    {
        private readonly sugerenciaServiceImpl _service;
        private readonly proyectoServiceImpl _proyectoService;

        public SugerenciaController(sugerenciaServiceImpl service, proyectoServiceImpl proyectoService)
        {
            _service = service;
            _proyectoService = proyectoService;
        }

        [HttpGet("proyecto/{idProyecto}")]
        public async Task<IActionResult> GetSugerenciasByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            var sugerencias = await _service.GetByProyectoAsync(idProyecto);
            return Ok(sugerencias);
        }

        [HttpPost]
        public async Task<IActionResult> PostSugerencia([FromBody] Sugerencia sugerencia)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, sugerencia.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            if (sugerencia.Idusuario <= 0)
            {
                sugerencia.Idusuario = IdUsuarioActual;
            }

            var creada = await _service.CrearAsync(sugerencia);
            return CreatedAtAction(nameof(GetSugerenciasByProyecto), new { idProyecto = creada.Idproyecto }, creada);
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> UpdateEstado(int id, [FromBody] string estado)
        {
            var sugerencia = await _service.GetByIdAsync(id);
            if (sugerencia is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, sugerencia.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var actualizado = await _service.ActualizarEstadoAsync(id, estado);
            return actualizado ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSugerencia(int id)
        {
            var sugerencia = await _service.GetByIdAsync(id);
            if (sugerencia is null) return NotFound();

            if (!EsArquitecto && sugerencia.Idusuario != IdUsuarioActual)
                return Forbid();

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
