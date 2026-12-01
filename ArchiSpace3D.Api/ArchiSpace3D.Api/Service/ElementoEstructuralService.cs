using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class ElementoEstructuralService : IElementoEstructuralService
    {
        private readonly IElementoEstructuralDao _dao;

        public ElementoEstructuralService(IElementoEstructuralDao dao) => _dao = dao;

        public Task<IEnumerable<Elementoestructural>> GetAllAsync() => _dao.GetAllAsync();

        public Task<IEnumerable<Elementoestructural>> GetByVersionesAsync(IEnumerable<int> idsVersiones) =>
            _dao.GetByVersionesAsync(idsVersiones);

        public Task<Elementoestructural?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

        public Task<IEnumerable<Elementoestructural>> GetByVersionDisenoAsync(int idVersionDiseno) =>
            _dao.GetByVersionDisenoAsync(idVersionDiseno);

        public Task<Elementoestructural> CrearAsync(Elementoestructural elemento) => _dao.CreateAsync(elemento);

        public Task<bool> ActualizarAsync(Elementoestructural elemento) => _dao.UpdateAsync(elemento);

        public Task<bool> EliminarAsync(int id) => _dao.DeleteAsync(id);
    }
}
