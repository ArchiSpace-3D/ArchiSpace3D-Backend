using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class NotificacionController : ArchiControllerBase
    {
        private readonly INotificacionService _service;
        private readonly IProyectoService _proyectoService;

        public NotificacionController(INotificacionService service, IProyectoService proyectoService)
        {
            _service = service;
            _proyectoService = proyectoService;
        }

        private async Task<IEnumerable<Notificacion>> ObtenerNotificacionesUsuarioAsync()
        {
            var ids = await ObtenerIdsProyectosUsuarioAsync(_proyectoService);
            return await _service.GetByProyectosAsync(ids);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await ObtenerNotificacionesUsuarioAsync());

        [HttpGet("mis-notificaciones")]
        public async Task<IActionResult> GetMisNotificaciones() =>
            Ok(await ObtenerNotificacionesUsuarioAsync());

        [HttpGet("usuario/{idUsuario}")]
        public async Task<IActionResult> GetByUsuario(int idUsuario)
        {
            if (idUsuario != IdUsuarioActual)
                return Forbid();

            return Ok(await ObtenerNotificacionesUsuarioAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var notificacion = await _service.GetByIdAsync(id);
            if (notificacion is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, notificacion.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(notificacion);
        }

        [HttpGet("proyecto/{idProyecto}")]
        public async Task<IActionResult> GetByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(await _service.GetByProyectoAsync(idProyecto));
        }

        [HttpGet("proyecto/{idProyecto}/no-leidas")]
        public async Task<IActionResult> GetNoLeidasByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(await _service.GetNoLeidasByProyectoAsync(idProyecto));
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearNotificacionRequest dto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, dto.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var notificacion = new Notificacion
            {
                Idproyecto = dto.Idproyecto,
                Idversiondiseno = dto.Idversiondiseno,
                Tipo = dto.Tipo?.Trim(),
                Mensaje = dto.Mensaje.Trim()
            };

            var creada = await _service.CrearAsync(notificacion);
            return CreatedAtAction(nameof(GetById), new { id = creada.Idnotificacion }, creada);
        }

        [HttpPut("leer-todas")]
        public async Task<IActionResult> MarcarTodasComoLeidas()
        {
            var ids = await ObtenerIdsProyectosUsuarioAsync(_proyectoService);
            int actualizadas = await _service.MarcarTodasComoLeidasAsync(ids);
            return Ok(new { actualizadas });
        }

        [HttpPut("{id}/leer")]
        public async Task<IActionResult> MarcarComoLeida(int id)
        {
            var notificacion = await _service.GetByIdAsync(id);
            if (notificacion is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, notificacion.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var actualizado = await _service.MarcarComoLeidaAsync(id);
            return actualizado ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var notificacion = await _service.GetByIdAsync(id);
            if (notificacion is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, notificacion.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
