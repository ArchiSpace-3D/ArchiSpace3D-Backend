using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class InvitacionController : ArchiControllerBase
    {
        private readonly IInvitacionService _service;
        private readonly IProyectoService _proyectoService;

        public InvitacionController(IInvitacionService service, IProyectoService proyectoService)
        {
            _service = service;
            _proyectoService = proyectoService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var inv = await _service.GetByIdAsync(id);
            if (inv is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, inv.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(inv);
        }

        [HttpGet("proyecto/{idProyecto}")]
        public async Task<IActionResult> GetByProyecto(int idProyecto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, idProyecto);
            if (noPertenece is not null) return noPertenece;

            return Ok(await _service.GetByProyectoAsync(idProyecto));
        }

        [HttpGet("arquitecto/{idArquitecto}")]
        public async Task<IActionResult> GetByArquitecto(int idArquitecto)
        {
            if (!EsArquitecto || idArquitecto != IdUsuarioActual)
                return Forbid();

            return Ok(await _service.GetByArquitectoAsync(idArquitecto));
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearInvitacionRequest dto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, dto.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var invitacion = new Invitacion
            {
                Idproyecto = dto.Idproyecto,
                Idarquitecto = IdUsuarioActual,
                Codigo = dto.Codigo.Trim().ToUpperInvariant(),
                Fechaexpiracion = dto.Fechaexpiracion,
                Usada = false
            };

            try
            {
                var creada = await _service.CrearAsync(invitacion);
                return CreatedAtAction(nameof(GetById), new { id = creada.Idinvitacion }, creada);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = "Cliente")]
        [HttpPut("codigo/{codigo}/usar")]
        public async Task<IActionResult> Usar(string codigo, [FromBody] UsarInvitacionRequest? request)
        {
            var idCliente = IdUsuarioActual;
            if (idCliente <= 0 && request != null) idCliente = request.IdClienteUsado;

            try
            {
                var usada = await _service.UsarInvitacionAsync(codigo, idCliente);
                return usada ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var invitacion = await _service.GetByIdAsync(id);
            if (invitacion is null) return NotFound();

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, invitacion.Idproyecto);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
