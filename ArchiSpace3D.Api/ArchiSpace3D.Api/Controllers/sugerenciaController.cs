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
        private readonly SupabaseStorageServiceImpl _storageService;

        public SugerenciaController(
            sugerenciaServiceImpl service,
            proyectoServiceImpl proyectoService,
            SupabaseStorageServiceImpl storageService)
        {
            _service = service;
            _proyectoService = proyectoService;
            _storageService = storageService;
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

            sugerencia.Idusuario = IdUsuarioActual;
            var creada = await _service.CrearAsync(sugerencia);
            return CreatedAtAction(nameof(GetSugerenciasByProyecto), new { idProyecto = creada.Idproyecto }, creada);
        }

        [HttpPost("{id}/imagen")]
        public async Task<IActionResult> UploadImagen(int id, IFormFile file)
        {
            var sugerencia = await _service.GetByIdAsync(id);
            if (sugerencia is null) return NotFound("La sugerencia no existe.");

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, sugerencia.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            if (!EsArquitecto && sugerencia.Idusuario != IdUsuarioActual)
                return Forbid();

            var (success, urlOrError) = await _storageService.SubirImagenAsync("proyectos", "sugerencia", id, file);
            if (!success)
                return BadRequest(urlOrError);

            await _service.ActualizarImagenAsync(id, urlOrError);
            return Ok(new { url = urlOrError });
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

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, sugerencia.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            if (!EsArquitecto && sugerencia.Idusuario != IdUsuarioActual)
                return Forbid();

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
