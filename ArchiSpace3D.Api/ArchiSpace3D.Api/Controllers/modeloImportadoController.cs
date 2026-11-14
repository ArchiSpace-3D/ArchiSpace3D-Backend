using ArchiSpace3D.Api.Models;
using ArchiSpace3D.Api.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [Route("api/[controller]")]
    public class modeloImportadoController : ArchiControllerBase
    {
        private readonly modeloImportadoServiceImpl _service;
        private readonly versionDiseñoServiceImpl _versionService;
        private readonly proyectoServiceImpl _proyectoService;

        public modeloImportadoController(
            modeloImportadoServiceImpl service,
            versionDiseñoServiceImpl versionService,
            proyectoServiceImpl proyectoService)
        {
            _service = service;
            _versionService = versionService;
            _proyectoService = proyectoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var modelo = await _service.GetByIdAsync(id);
            return modelo is null ? NotFound() : Ok(modelo);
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
        public async Task<IActionResult> Crear([FromBody] Modeloimportado modelo)
        {
            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, modelo.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

            var creado = await _service.CrearAsync(modelo);
            return CreatedAtAction(nameof(GetById), new { id = creado.Idmodeloimportado }, creado);
        }

        [Authorize(Roles = "Arquitecto")]
        [HttpPut("{id}/transform")]
        public async Task<IActionResult> ActualizarTransform(int id, [FromBody] Modeloimportado modelo)
        {
            if (id != modelo.Idmodeloimportado) return BadRequest("El id de la URL no coincide con el del body.");

            var noPertenece = await ValidarPertenenciaPorVersionAsync(_versionService, _proyectoService, modelo.Idversiondiseno);
            if (noPertenece is not null) return noPertenece;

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
