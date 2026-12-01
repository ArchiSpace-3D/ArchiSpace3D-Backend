using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class sugerenciaService : sugerenciaServiceImpl
    {
        private readonly sugerenciaDAOImpl _dao;
        private readonly notificacionServiceImpl _notificacionService;

        public sugerenciaService(sugerenciaDAOImpl dao, notificacionServiceImpl notificacionService)
        {
            _dao = dao;
            _notificacionService = notificacionService;
        }

        public Task<IEnumerable<Sugerencia>> GetByProyectoAsync(int idProyecto) =>
            _dao.GetByProyectoAsync(idProyecto);

        public Task<Sugerencia?> GetByIdAsync(int id) =>
            _dao.GetByIdAsync(id);

        public async Task<Sugerencia> CrearAsync(Sugerencia sugerencia)
        {
            var creada = await _dao.CreateAsync(sugerencia);
            try
            {
                await _notificacionService.NotificarCambioAsync(
                    creada.Idproyecto,
                    "nueva_sugerencia",
                    $"Nueva sugerencia registrada: {creada.Titulo}");
            }
            catch { }
            return creada;
        }

        public async Task<bool> ActualizarEstadoAsync(int id, string estado)
        {
            var actualizada = await _dao.UpdateEstadoAsync(id, estado);
            if (actualizada is null) return false;

            try
            {
                await _notificacionService.NotificarCambioAsync(
                    actualizada.Idproyecto,
                    "estado_sugerencia",
                    $"La sugerencia '{actualizada.Titulo}' cambió a estado: {actualizada.Estado}.");
            }
            catch { }
            return true;
        }

        public async Task<bool> ActualizarImagenAsync(int id, string imagenUrl)
        {
            var actualizada = await _dao.UpdateImagenAsync(id, imagenUrl);
            return actualizada is not null;
        }

        public Task<bool> EliminarAsync(int id) =>
            _dao.DeleteAsync(id);
    }
}
