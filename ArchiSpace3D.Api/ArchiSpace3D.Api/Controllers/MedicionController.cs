using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class MedicionController : ArchiControllerBase
    {
        private readonly IMedicionService _service;
        private readonly IProyectoService _proyectoService;

        public MedicionController(IMedicionService service, IProyectoService proyectoService)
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
        public async Task<IActionResult> Crear([FromBody] CrearMedicionRequest dto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, dto.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var medicion = new Medicion
            {
                Idproyecto = dto.Idproyecto,
                Puntoinicial = string.IsNullOrWhiteSpace(dto.Puntoinicial) ? "{\"x\":0,\"y\":0,\"z\":0}" : dto.Puntoinicial,
                Puntofinal = string.IsNullOrWhiteSpace(dto.Puntofinal) ? "{\"x\":0,\"y\":0,\"z\":0}" : dto.Puntofinal,
                Distancia = dto.Distancia,
                Fechamedicion = dto.Fechamedicion,
                Etapa = dto.Etapa?.Trim(),
                Partida = dto.Partida?.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                Veces = dto.Veces,
                Largo = dto.Largo,
                Ancho = dto.Ancho,
                Alto = dto.Alto,
                Unidad = dto.Unidad?.Trim(),
                Totalparcial = dto.Totalparcial
            };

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
