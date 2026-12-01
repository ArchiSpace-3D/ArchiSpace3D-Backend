using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class EspacioFisicoService : IEspacioFisicoService
    {
        private readonly IEspacioFisicoDao _dao;

        public EspacioFisicoService(IEspacioFisicoDao dao) => _dao = dao;

        public Task<IEnumerable<Espaciofisico>> GetAllAsync() => _dao.GetAllAsync();

        public Task<IEnumerable<Espaciofisico>> GetByProyectosAsync(IEnumerable<int> idsProyectos) =>
            _dao.GetByProyectosAsync(idsProyectos);

        public Task<Espaciofisico?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

        public Task<Espaciofisico?> GetByProyectoAsync(int idProyecto) =>
            _dao.GetByProyectoAsync(idProyecto);

        public Task<IEnumerable<Espaciofisico>> GetListByProyectoAsync(int idProyecto) =>
            _dao.GetListByProyectoAsync(idProyecto);

        public Task<Espaciofisico> CrearAsync(Espaciofisico espacio) => _dao.CreateAsync(espacio);

        public Task<bool> ActualizarAsync(Espaciofisico espacio) => _dao.UpdateAsync(espacio);

        public Task<bool> EliminarAsync(int id) => _dao.DeleteAsync(id);
    }
}
