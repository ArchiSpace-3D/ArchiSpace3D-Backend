using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class ProyectoController : ArchiControllerBase
    {
        private readonly IProyectoService _proyectoService;
        private readonly ISupabaseStorageService _storageService;

        public ProyectoController(IProyectoService proyectoService, ISupabaseStorageService storageService)
        {
            _proyectoService = proyectoService;
            _storageService = storageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            EsArquitecto
                ? Ok(await _proyectoService.GetByArquitectoAsync(IdUsuarioActual))
                : Ok(await _proyectoService.GetByClienteAsync(IdUsuarioActual));

        [HttpGet("resumen")]
        public async Task<IActionResult> GetResumen() =>
            Ok(await _proyectoService.GetResumenByUsuarioAsync(IdUsuarioActual, EsArquitecto));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, id);
            if (noPertenece is not null) return noPertenece;

            var proyecto = await _proyectoService.GetByIdAsync(id);
            return proyecto is null ? NotFound() : Ok(proyecto);
        }

        [HttpGet("arquitecto/{idArquitecto}")]
        public async Task<IActionResult> GetByArquitecto(int idArquitecto)
        {
            if (!EsArquitecto || idArquitecto != IdUsuarioActual)
                return Forbid();

            return Ok(await _proyectoService.GetByArquitectoAsync(idArquitecto));
        }

        [HttpGet("cliente/{idCliente}")]
        public async Task<IActionResult> GetByCliente(int idCliente)
        {
            if (EsArquitecto || idCliente != IdUsuarioActual)
                return Forbid();

            return Ok(await _proyectoService.GetByClienteAsync(idCliente));
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearProyectoRequest dto)
        {
            var proyecto = new Proyecto
            {
                Idarquitecto = IdUsuarioActual,
                Idcliente = dto.Idcliente is > 0 ? dto.Idcliente : null,
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                Ubicacion = dto.Ubicacion?.Trim(),
                Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Borrador" : dto.Estado.Trim(),
                Presupuesto = dto.Presupuesto,
                Codigosalaactiva = string.IsNullOrWhiteSpace(dto.Codigosalaactiva) ? null : dto.Codigosalaactiva.Trim().ToUpperInvariant()
            };

            try
            {
                var creado = await _proyectoService.CrearAsync(proyecto);
                return CreatedAtAction(nameof(GetById), new { id = creado.Idproyecto }, creado);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarProyectoRequest dto)
        {
            if (id != dto.Idproyecto) return BadRequest("El id de la URL no coincide con el del body.");

            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, id);
            if (noPertenece is not null) return noPertenece;

            var proyecto = new Proyecto
            {
                Idproyecto = id,
                Idcliente = dto.Idcliente,
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                Ubicacion = dto.Ubicacion?.Trim(),
                Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Borrador" : dto.Estado.Trim(),
                Presupuesto = dto.Presupuesto,
                Imagenurl = dto.Imagenurl
            };

            var actualizado = await _proyectoService.ActualizarAsync(proyecto);
            return actualizado ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, id);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _proyectoService.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }

        [HttpPost("{id}/activar-sala")]
        public async Task<IActionResult> ActivarSala(int id)
        {
            var proyecto = await _proyectoService.GetByIdAsync(id);
            if (proyecto is null) return NotFound();

            if (IdUsuarioActual != proyecto.Idarquitecto)
                return Forbid();

            var (success, codigo) = await _proyectoService.ActivarSalaAsync(id);
            return success ? Ok(new { codigo }) : StatusCode(500);
        }

        [HttpPost("{id}/imagen")]
        public async Task<IActionResult> UploadImagen(int id, IFormFile file)
        {
            var proyecto = await _proyectoService.GetByIdAsync(id);
            if (proyecto is null) return NotFound();

            if (IdUsuarioActual != proyecto.Idarquitecto)
                return Forbid();

            if (file == null || file.Length == 0)
                return BadRequest("No se proporcionó ningún archivo.");

            var (success, urlOrError) = await _storageService.SubirImagenAsync("proyectos", "proyecto", id, file);
            if (!success)
                return BadRequest(urlOrError);

            await _proyectoService.ActualizarImagenAsync(id, urlOrError);
            return Ok(new { url = urlOrError });
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPost("{id}/plano")]
        public async Task<IActionResult> GuardarPlano(int id, [FromBody] GuardarPlanoRequest dto)
        {
            var noPertenece = await ValidarPertenenciaProyectoAsync(_proyectoService, id);
            if (noPertenece is not null) return noPertenece;

            try
            {
                using var _ = System.Text.Json.JsonDocument.Parse(dto.Puntosreferencia);
            }
            catch (System.Text.Json.JsonException)
            {
                return BadRequest("El contenido del plano no tiene un formato JSON válido.");
            }

            var version = await _proyectoService.GuardarPlanoAsync(id, dto.Puntosreferencia);
            return Ok(new
            {
                idversiondiseno = version.Idversiondiseno,
                numeroversion = version.Numeroversion,
                fechacreacion = version.Fechacreacion
            });
        }
    }
}
