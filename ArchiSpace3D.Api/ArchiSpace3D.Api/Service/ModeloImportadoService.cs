using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class ModeloImportadoService : IModeloImportadoService
    {
        private readonly IModeloImportadoDao _dao;

        public ModeloImportadoService(IModeloImportadoDao dao) => _dao = dao;

        public Task<IEnumerable<Modeloimportado>> GetAllAsync() => _dao.GetAllAsync();

        public Task<IEnumerable<Modeloimportado>> GetByVersionesAsync(IEnumerable<int> idsVersiones) =>
            _dao.GetByVersionesAsync(idsVersiones);

        public Task<Modeloimportado?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

        public Task<IEnumerable<Modeloimportado>> GetByVersionDisenoAsync(int idVersionDiseno) =>
            _dao.GetByVersionDisenoAsync(idVersionDiseno);

        public Task<Modeloimportado> CrearAsync(Modeloimportado modelo) => _dao.CreateAsync(modelo);

        public Task<bool> ActualizarTransformAsync(Modeloimportado modelo) => _dao.UpdateTransformAsync(modelo);

        public Task<bool> EliminarAsync(int id) => _dao.DeleteAsync(id);
    }
}
