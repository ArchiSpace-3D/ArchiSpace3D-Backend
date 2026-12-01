using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Service
{
    public class InvitacionService : IInvitacionService
    {
        private readonly IInvitacionDao _dao;

        public InvitacionService(IInvitacionDao dao) => _dao = dao;

        public Task<IEnumerable<Invitacion>> GetAllAsync() => _dao.GetAllAsync();

        public Task<Invitacion?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

        public Task<Invitacion?> GetByCodigoAsync(string codigo) => _dao.GetByCodigoAsync(codigo);

        public Task<IEnumerable<Invitacion>> GetByProyectoAsync(int idProyecto) =>
            _dao.GetByProyectoAsync(idProyecto);

        public Task<IEnumerable<Invitacion>> GetByArquitectoAsync(int idArquitecto) =>
            _dao.GetByArquitectoAsync(idArquitecto);

        public async Task<Invitacion> CrearAsync(Invitacion invitacion)
        {
            if (await _dao.ExistsByCodigoAsync(invitacion.Codigo))
                throw new InvalidOperationException("Ya existe una invitación con ese código.");

            return await _dao.CreateAsync(invitacion);
        }

        public async Task<bool> UsarInvitacionAsync(string codigo, int idClienteUsado)
        {
            var invitacion = await _dao.GetByCodigoAsync(codigo);

            if (invitacion is null)
                throw new InvalidOperationException("El código de invitación no existe.");

            if (invitacion.Usada == true)
                throw new InvalidOperationException("Esta invitación ya fue usada.");

            if (invitacion.Fechaexpiracion.HasValue && invitacion.Fechaexpiracion.Value < DateTime.UtcNow)
                throw new InvalidOperationException("Esta invitación ya expiró.");

            return await _dao.MarcarComoUsadaAsync(invitacion.Idinvitacion, idClienteUsado);
        }

        public Task<bool> EliminarAsync(int id) => _dao.DeleteAsync(id);
    }
}
