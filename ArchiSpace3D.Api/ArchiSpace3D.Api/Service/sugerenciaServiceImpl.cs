using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public interface sugerenciaServiceImpl
    {
        Task<IEnumerable<Sugerencia>> GetByProyectoAsync(int idProyecto);
        Task<Sugerencia?> GetByIdAsync(int id);
        Task<Sugerencia> CrearAsync(Sugerencia sugerencia);
        Task<bool> ActualizarEstadoAsync(int id, string estado);
        Task<bool> ActualizarImagenAsync(int id, string imagenUrl);
        Task<bool> EliminarAsync(int id);
    }
}
