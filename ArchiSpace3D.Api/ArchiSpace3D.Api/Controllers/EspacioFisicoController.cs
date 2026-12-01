using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class EspacioFisicoController : ArchiControllerBase
    {
        private readonly IEspacioFisicoService _service;
        private readonly IProyectoService _proyectoService;

        public EspacioFisicoController(IEspacioFisicoService service, IProyectoService proyectoService)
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
            var espacio = await _service.GetByIdAsync(id);
            if (espacio is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, espacio.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(espacio);
        }

        [HttpGet("proyecto/{idProyecto}")]
        public async Task<IActionResult> GetByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            var espacio = await _service.GetByProyectoAsync(idProyecto);
            return espacio is null ? NotFound() : Ok(espacio);
        }

        [HttpGet("proyecto/{idProyecto}/lista")]
        public async Task<IActionResult> GetListaByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(await _service.GetListByProyectoAsync(idProyecto));
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearEspacioFisicoRequest dto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, dto.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var espacio = new Espaciofisico
            {
                Idproyecto = dto.Idproyecto,
                Descripcion = dto.Descripcion?.Trim(),
                Anchoaproximado = dto.Anchoaproximado,
                Largoaproximado = dto.Largoaproximado,
                Altoaproximado = dto.Altoaproximado,
                Puntosreferencia = string.IsNullOrWhiteSpace(dto.Puntosreferencia) ? "[]" : dto.Puntosreferencia,
                Orientacionazimuth = dto.Orientacionazimuth,
                Fechacaptura = dto.Fechacaptura
            };

            try
            {
                var creado = await _service.CrearAsync(espacio);
                return CreatedAtAction(nameof(GetById), new { id = creado.Idespaciofisico }, creado);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarEspacioFisicoRequest dto)
        {
            if (id != dto.Idespaciofisico) return BadRequest("El id de la URL no coincide con el del body.");

            var existente = await _service.GetByIdAsync(id);
            if (existente is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, existente.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var espacio = new Espaciofisico
            {
                Idespaciofisico = id,
                Idproyecto = existente.Idproyecto,
                Descripcion = dto.Descripcion?.Trim(),
                Anchoaproximado = dto.Anchoaproximado,
                Largoaproximado = dto.Largoaproximado,
                Altoaproximado = dto.Altoaproximado,
                Puntosreferencia = dto.Puntosreferencia ?? existente.Puntosreferencia,
                Orientacionazimuth = dto.Orientacionazimuth,
                Fechacaptura = dto.Fechacaptura
            };

            var actualizado = await _service.ActualizarAsync(espacio);
            return actualizado ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var espacio = await _service.GetByIdAsync(id);
            if (espacio is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, espacio.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
