using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class ProyectoService : IProyectoService
    {
        private readonly IProyectoDao _proyectoDao;
        private readonly INotificacionService _notificacionService;

        public ProyectoService(IProyectoDao proyectoDao, INotificacionService notificacionService)
        {
            _proyectoDao = proyectoDao;
            _notificacionService = notificacionService;
        }

        public Task<IEnumerable<Proyecto>> GetAllAsync() => _proyectoDao.GetAllAsync();

        public Task<Proyecto?> GetByIdAsync(int id) => _proyectoDao.GetByIdAsync(id);

        public Task<IEnumerable<Proyecto>> GetByArquitectoAsync(int idArquitecto) =>
            _proyectoDao.GetByArquitectoAsync(idArquitecto);

        public Task<IEnumerable<Proyecto>> GetByClienteAsync(int idCliente) =>
            _proyectoDao.GetByClienteAsync(idCliente);

        public async Task<Proyecto> CrearAsync(Proyecto proyecto)
        {
            if (!string.IsNullOrEmpty(proyecto.Codigosalaactiva) &&
                await _proyectoDao.ExistsByCodigoSalaActivaAsync(proyecto.Codigosalaactiva))
            {
                throw new InvalidOperationException("Ya existe un proyecto con ese código de sala activa.");
            }

            return await _proyectoDao.CreateAsync(proyecto);
        }

        public async Task<bool> ActualizarAsync(Proyecto proyecto)
        {
            var result = await _proyectoDao.UpdateAsync(proyecto);
            if (result)
            {
                await _notificacionService.NotificarCambioAsync(
                    proyecto.Idproyecto,
                    "Edicion",
                    "El proyecto ha sido modificado.");
            }
            return result;
        }

        public Task<bool> EliminarAsync(int id) => _proyectoDao.DeleteAsync(id);

        public async Task<bool?> TieneAccesoAsync(int idProyecto, int idUsuario, string rol)
        {
            var proyecto = await _proyectoDao.GetByIdAsync(idProyecto);
            if (proyecto is null) return null;

            return string.Equals(rol, "Arquitecto", StringComparison.OrdinalIgnoreCase)
                ? proyecto.Idarquitecto == idUsuario
                : proyecto.Idcliente == idUsuario;
        }

        public async Task<(bool Success, string Codigo)> ActivarSalaAsync(int idProyecto)
        {
            var proyecto = await _proyectoDao.GetByIdAsync(idProyecto);
            if (proyecto is null) return (false, string.Empty);

            var codigo = !string.IsNullOrWhiteSpace(proyecto.Codigosalaactiva)
                ? proyecto.Codigosalaactiva.Trim().ToUpperInvariant()
                : $"SALA-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";

            var ok = await _proyectoDao.ActivarSalaAsync(idProyecto, codigo);
            return (ok, codigo);
        }

        public Task<bool> ActualizarImagenAsync(int idProyecto, string imagenUrl) =>
            _proyectoDao.ActualizarImagenAsync(idProyecto, imagenUrl);

        public async Task<Versiondiseno> GuardarPlanoAsync(int idProyecto, string planJson)
        {
            var nuevaVersion = await _proyectoDao.GuardarPlanoAtomicoAsync(idProyecto, planJson);
            try
            {
                await _notificacionService.NotificarCambioAsync(
                    idProyecto,
                    "version_creada",
                    $"El arquitecto guardó la versión {nuevaVersion.Numeroversion} del plano.",
                    nuevaVersion.Idversiondiseno);
            }
            catch { }

            return nuevaVersion;
        }

        public Task<List<ProyectoResumenDto>> GetResumenByUsuarioAsync(int idUsuario, bool esArquitecto) =>
            _proyectoDao.GetResumenByUsuarioAsync(idUsuario, esArquitecto);
    }
}
