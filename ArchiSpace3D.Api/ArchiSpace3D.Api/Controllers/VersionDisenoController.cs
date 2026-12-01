using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/versionDiseno")]
    [Route("api/versionDiseño")]
    public class VersionDisenoController : ArchiControllerBase
    {
        private readonly IVersionDisenoService _service;
        private readonly IProyectoService _proyectoService;

        public VersionDisenoController(IVersionDisenoService service, IProyectoService proyectoService)
        {
            _service = service;
            _proyectoService = proyectoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ids = await ObtenerIdsProyectosUsuarioAsync(_proyectoService);
            return Ok(await _service.GetByProyectosAsync(ids));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var version = await _service.GetByIdAsync(id);
            if (version is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, version.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(version);
        }

        [HttpGet("proyecto/{idProyecto}")]
        public async Task<IActionResult> GetByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(await _service.GetByProyectoAsync(idProyecto));
        }

        [HttpGet("proyecto/{idProyecto}/actual")]
        public async Task<IActionResult> GetVersionActual(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            var actual = await _service.GetVersionActualAsync(idProyecto);
            return actual is null ? NotFound() : Ok(actual);
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearVersionDisenoRequest dto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, dto.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var version = new Versiondiseno
            {
                Idproyecto = dto.Idproyecto,
                Numeroversion = dto.Numeroversion,
                Esactual = dto.Esactual,
                Fechacreacion = dto.Fechacreacion,
                Puntosreferencia = dto.Puntosreferencia
            };

            try
            {
                var creada = await _service.CrearAsync(version);
                return CreatedAtAction(nameof(GetById), new { id = creada.Idversiondiseno }, creada);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarVersionDisenoRequest dto)
        {
            if (id != dto.Idversiondiseno) return BadRequest("El id de la URL no coincide con el del body.");

            var existente = await _service.GetByIdAsync(id);
            if (existente is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, existente.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var version = new Versiondiseno
            {
                Idversiondiseno = id,
                Idproyecto = existente.Idproyecto,
                Numeroversion = existente.Numeroversion,
                Esactual = dto.Esactual,
                Puntosreferencia = dto.Puntosreferencia
            };

            var actualizado = await _service.ActualizarAsync(version);
            return actualizado ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}/actual")]
        public async Task<IActionResult> MarcarComoActual(int id, [FromBody] MarcarActualRequest request)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, request.IdProyecto);
            if (noPertenece is not null) return noPertenece;

            var actualizado = await _service.MarcarComoActualAsync(id, request.IdProyecto);
            return actualizado ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var version = await _service.GetByIdAsync(id);
            if (version is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, version.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
