using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class MedicionService : IMedicionService
    {
        private readonly IMedicionDao _dao;

        public MedicionService(IMedicionDao dao) => _dao = dao;

        public Task<IEnumerable<Medicion>> GetAllAsync() => _dao.GetAllAsync();

        public Task<IEnumerable<Medicion>> GetByProyectosAsync(IEnumerable<int> idsProyectos) =>
            _dao.GetByProyectosAsync(idsProyectos);

        public Task<Medicion?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

        public Task<IEnumerable<Medicion>> GetByProyectoAsync(int idProyecto) =>
            _dao.GetByProyectoAsync(idProyecto);

        public Task<Medicion> CreateAsync(Medicion medicion) => _dao.CreateAsync(medicion);

        public Task<bool> DeleteAsync(int id) => _dao.DeleteAsync(id);
    }
}
