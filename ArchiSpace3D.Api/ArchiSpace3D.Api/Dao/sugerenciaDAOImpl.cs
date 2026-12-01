using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Dao
{
    public interface sugerenciaDAOImpl
    {
        Task<IEnumerable<Sugerencia>> GetByProyectoAsync(int idProyecto);
        Task<Sugerencia?> GetByIdAsync(int id);
        Task<Sugerencia> CreateAsync(Sugerencia sugerencia);
        Task<Sugerencia?> UpdateEstadoAsync(int id, string estado);
        Task<Sugerencia?> UpdateImagenAsync(int id, string imagenUrl);
        Task<bool> DeleteAsync(int id);
    }
}
