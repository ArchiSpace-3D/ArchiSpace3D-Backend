using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/elementoEstructural")]
    [Route("api/elementoeEstructural")]
    public class ElementoEstructuralController : ArchiControllerBase
    {
        private readonly IElementoEstructuralService _service;
        private readonly IVersionDisenoService _versionService;
        private readonly IProyectoService _proyectoService;

        public ElementoEstructuralController(
            IElementoEstructuralService service,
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
            var elemento = await _service.GetByIdAsync(id);
            if (elemento is null) return NotFound();

            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, elemento.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            return Ok(elemento);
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
        public async Task<IActionResult> Crear([FromBody] CrearElementoEstructuralRequest dto)
        {
            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, dto.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            var elemento = new Elementoestructural
            {
                Idversiondiseno = dto.Idversiondiseno,
                Tipo = dto.Tipo.Trim(),
                Material = dto.Material?.Trim(),
                Posicionx = dto.Posicionx ?? 0m,
                Posiciony = dto.Posiciony ?? 0m,
                Posicionz = dto.Posicionz ?? 0m,
                Dimensionancho = dto.Dimensionancho ?? 0m,
                Dimensionalto = dto.Dimensionalto ?? 0m,
                Dimensionprofundidad = dto.Dimensionprofundidad ?? 0m
            };

            var creado = await _service.CrearAsync(elemento);
            return CreatedAtAction(nameof(GetById), new { id = creado.Idelementoestructural }, creado);
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarElementoEstructuralRequest dto)
        {
            if (id != dto.Idelementoestructural) return BadRequest("El id de la URL no coincide con el del body.");

            var existente = await _service.GetByIdAsync(id);
            if (existente is null) return NotFound();

            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, existente.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            var elemento = new Elementoestructural
            {
                Idelementoestructural = id,
                Idversiondiseno = existente.Idversiondiseno,
                Tipo = dto.Tipo.Trim(),
                Material = dto.Material?.Trim(),
                Posicionx = dto.Posicionx,
                Posiciony = dto.Posiciony,
                Posicionz = dto.Posicionz,
                Dimensionancho = dto.Dimensionancho,
                Dimensionalto = dto.Dimensionalto,
                Dimensionprofundidad = dto.Dimensionprofundidad
            };

            var actualizado = await _service.ActualizarAsync(elemento);
            return actualizado ? NoContent() : NotFound();
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var elemento = await _service.GetByIdAsync(id);
            if (elemento is null) return NotFound();

            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, elemento.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            var eliminado = await _service.EliminarAsync(id);
            return eliminado ? NoContent() : NotFound();
        }
    }
}
