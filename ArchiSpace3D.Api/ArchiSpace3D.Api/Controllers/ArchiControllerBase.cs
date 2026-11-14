using ArchiSpace3D.Api.Service;
using ArchiSpace3D.Api.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiSpace3D.Api.Controllers
{
    [ApiController]
    [Authorize]
    public abstract class ArchiControllerBase : ControllerBase
    {
        protected int IdUsuarioActual => User.GetIdUsuario();
        protected string RolActual => User.GetRol();
        protected bool EsArquitecto => string.Equals(RolActual, "Arquitecto", StringComparison.OrdinalIgnoreCase);

        protected async Task<IActionResult?> ValidarPertenenciaProyectoAsync(proyectoServiceImpl proyectoService, int idProyecto)
        {
            var acceso = await proyectoService.TieneAccesoAsync(idProyecto, IdUsuarioActual, RolActual);
            if (acceso is null) return NotFound($"El proyecto {idProyecto} no existe.");
            return acceso == false ? Forbid() : null;
        }

        protected async Task<IActionResult?> ValidarPertenenciaPorVersionAsync(
            versionDiseñoServiceImpl versionService,
            proyectoServiceImpl proyectoService,
            int idVersionDiseno)
        {
            var version = await versionService.GetByIdAsync(idVersionDiseno);
            if (version is null) return NotFound("La versión de diseño no existe.");
            return await ValidarPertenenciaProyectoAsync(proyectoService, version.Idproyecto);
        }

        protected async Task<HashSet<int>> ObtenerIdsProyectosUsuarioAsync(proyectoServiceImpl proyectoService)
        {
            var proyectos = EsArquitecto
                ? await proyectoService.GetByArquitectoAsync(IdUsuarioActual)
                : await proyectoService.GetByClienteAsync(IdUsuarioActual);
            return proyectos.Select(p => p.Idproyecto).ToHashSet();
        }
    }
}
