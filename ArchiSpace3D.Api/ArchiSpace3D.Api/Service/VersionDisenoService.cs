using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class VersionDisenoService : IVersionDisenoService
    {
        private readonly IVersionDisenoDao _dao;
        private readonly INotificacionService _notificacionService;

        public VersionDisenoService(IVersionDisenoDao dao, INotificacionService notificacionService)
        {
            _dao = dao;
            _notificacionService = notificacionService;
        }

        public Task<IEnumerable<Versiondiseno>> GetAllAsync() => _dao.GetAllAsync();

        public Task<IEnumerable<Versiondiseno>> GetByProyectosAsync(IEnumerable<int> idsProyectos) =>
            _dao.GetByProyectosAsync(idsProyectos);

        public Task<Versiondiseno?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

        public Task<IEnumerable<Versiondiseno>> GetByProyectoAsync(int idProyecto) =>
            _dao.GetByProyectoAsync(idProyecto);

        public Task<Versiondiseno?> GetVersionActualAsync(int idProyecto) =>
            _dao.GetVersionActualAsync(idProyecto);

        public async Task<Versiondiseno> CrearAsync(Versiondiseno version)
        {
            if (await _dao.ExistsNumeroVersionAsync(version.Idproyecto, version.Numeroversion))
                throw new InvalidOperationException("Ya existe esa versión de diseño para este proyecto.");

            var creada = await _dao.CreateAsync(version);

            await _notificacionService.NotificarCambioAsync(
                creada.Idproyecto,
                "version_creada",
                $"El arquitecto creó la versión {creada.Numeroversion} del diseño.",
                creada.Idversiondiseno);

            return creada;
        }

        public Task<bool> ActualizarAsync(Versiondiseno version) => _dao.UpdateAsync(version);

        public async Task<bool> MarcarComoActualAsync(int id, int idProyecto)
        {
            var actualizado = await _dao.MarcarComoActualAsync(id, idProyecto);

            if (actualizado)
            {
                await _notificacionService.NotificarCambioAsync(
                    idProyecto,
                    "version_actual_cambiada",
                    "El arquitecto cambió la versión actual del diseño.",
                    id);
            }

            return actualizado;
        }

        public Task<bool> EliminarAsync(int id) => _dao.DeleteAsync(id);
    }
}
