using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class ModeloImportadoController : ArchiControllerBase
    {
        private readonly IModeloImportadoService _service;
        private readonly IVersionDisenoService _versionService;
        private readonly IProyectoService _proyectoService;

        public ModeloImportadoController(
            IModeloImportadoService service,
            IVersionDisenoService versionService,
            IProyectoService proyectoService)
        {
            _service = service;
            _versionService = versionService;
            _proyectoService = proyectoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var idsProyectos = await ObtenerIdsProyectosUsuarioAsync(_proyectoService);
            var versiones = await _versionService.GetByProyectosAsync(idsProyectos);
            var idsVersiones = versiones.Select(v => v.Idversiondiseno);
            return Ok(await _service.GetByVersionesAsync(idsVersiones));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var modelo = await _service.GetByIdAsync(id);
            if (modelo is null) return NotFound();

            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, modelo.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            return Ok(modelo);
        }

        [HttpGet("version/{idVersionDiseno}")]
        public async Task<IActionResult> GetByVersionDiseno(int idVersionDiseno)
        {
            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, idVersionDiseno);
            if (noPertenece is not null) return noPertenece;

            return Ok(await _service.GetByVersionDisenoAsync(idVersionDiseno));
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearModeloImportadoRequest dto)
        {
            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, dto.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            var modelo = new Modeloimportado
            {
                Idversiondiseno = dto.Idversiondiseno,
                Nombrearchivo = dto.Nombrearchivo.Trim(),
                Formato = dto.Formato.Trim(),
                Rutastorage = dto.Rutastorage.Trim(),
                Posicionx = dto.Posicionx,
                Posiciony = dto.Posiciony,
                Posicionz = dto.Posicionz,
                Rotacionx = dto.Rotacionx,
                Rotaciony = dto.Rotaciony,
                Rotacionz = dto.Rotacionz,
                Escalax = dto.Escalax,
                Escalay = dto.Escalay,
                Escalaz = dto.Escalaz
            };

            var creado = await _service.CrearAsync(modelo);
            return CreatedAtAction(nameof(GetById), new { id = creado.Idmodeloimportado }, creado);
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}/transform")]
        public async Task<IActionResult> ActualizarTransform(int id, [FromBody] ActualizarTransformModeloRequest dto)
        {
            if (id != dto.Idmodeloimportado) return BadRequest("El id de la URL no coincide con el del body.");

            var existente = await _service.GetByIdAsync(id);
            if (existente is null) return NotFound();

            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, existente.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            var modelo = new Modeloimportado
            {
                Idmodeloimportado = id,
                Idversiondiseno = existente.Idversiondiseno,
                Posicionx = dto.Posicionx,
                Posiciony = dto.Posiciony,
                Posicionz = dto.Posicionz,
                Rotacionx = dto.Rotacionx,
                Rotaciony = dto.Rotaciony,
                Rotacionz = dto.Rotacionz,
                Escalax = dto.Escalax,
                Escalay = dto.Escalay,
                Escalaz = dto.Escalaz
            };

            var actualizado = await _service.ActualizarTransformAsync(modelo);
            return actualizado ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var modelo = await _service.GetByIdAsync(id);
            if (modelo is null) return NotFound();

            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, modelo.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
