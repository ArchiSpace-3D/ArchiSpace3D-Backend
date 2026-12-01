using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;

namespace ArchiSpace3D.Api.Dao
{
    public interface IUsuarioDao
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario?> GetByEmailAsync(string email);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByNumeroDocumentoAsync(string numeroDocumento);
        Task<Usuario> CreateAsync(Usuario usuario);
        Task<bool> UpdateAsync(Usuario usuario);
        Task<bool> ActualizarFcmTokenAsync(int idUsuario, string token);
        Task<bool> DeleteAsync(int id);
    }

    public interface IProyectoDao
    {
        Task<IEnumerable<Proyecto>> GetAllAsync();
        Task<Proyecto?> GetByIdAsync(int id);
        Task<IEnumerable<Proyecto>> GetByClienteAsync(int idCliente);
        Task<IEnumerable<Proyecto>> GetByArquitectoAsync(int idArquitecto);
        Task<bool> ExistsByCodigoSalaActivaAsync(string codigoSala);
        Task<Proyecto> CreateAsync(Proyecto proyecto);
        Task<bool> UpdateAsync(Proyecto proyecto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ActivarSalaAsync(int idProyecto, string codigo);
        Task<bool> ActualizarImagenAsync(int idProyecto, string imagenUrl);
        Task<Versiondiseno> GuardarPlanoAtomicoAsync(int idProyecto, string planJson);
        Task<List<ProyectoResumenDto>> GetResumenByUsuarioAsync(int idUsuario, bool esArquitecto);
    }

    public interface ISugerenciaDao
    {
        Task<IEnumerable<Sugerencia>> GetByProyectoAsync(int idProyecto);
        Task<Sugerencia?> GetByIdAsync(int id);
        Task<Sugerencia> CreateAsync(Sugerencia sugerencia);
        Task<Sugerencia?> UpdateEstadoAsync(int id, string estado);
        Task<Sugerencia?> UpdateImagenAsync(int id, string imagenUrl);
        Task<bool> DeleteAsync(int id);
    }

    public interface IMedicionDao
    {
        Task<IEnumerable<Medicion>> GetAllAsync();
        Task<IEnumerable<Medicion>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Medicion?> GetByIdAsync(int id);
        Task<IEnumerable<Medicion>> GetByProyectoAsync(int idProyecto);
        Task<Medicion> CreateAsync(Medicion medicion);
        Task<bool> DeleteAsync(int id);
    }

    public interface IEspacioFisicoDao
    {
        Task<IEnumerable<Espaciofisico>> GetAllAsync();
        Task<IEnumerable<Espaciofisico>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Espaciofisico?> GetByIdAsync(int id);
        Task<Espaciofisico?> GetByProyectoAsync(int idProyecto);
        Task<IEnumerable<Espaciofisico>> GetListByProyectoAsync(int idProyecto);
        Task<bool> ExistsByProyectoAsync(int idProyecto);
        Task<Espaciofisico> CreateAsync(Espaciofisico espacio);
        Task<bool> UpdateAsync(Espaciofisico espacio);
        Task<bool> DeleteAsync(int id);
    }

    public interface IInvitacionDao
    {
        Task<IEnumerable<Invitacion>> GetAllAsync();
        Task<Invitacion?> GetByIdAsync(int id);
        Task<Invitacion?> GetByCodigoAsync(string codigo);
        Task<IEnumerable<Invitacion>> GetByProyectoAsync(int idProyecto);
        Task<IEnumerable<Invitacion>> GetByArquitectoAsync(int idArquitecto);
        Task<bool> ExistsByCodigoAsync(string codigo);
        Task<Invitacion> CreateAsync(Invitacion invitacion);
        Task<bool> MarcarComoUsadaAsync(int id, int idClienteUsado);
        Task<bool> DeleteAsync(int id);
    }

    public interface INotificacionDao
    {
        Task<IEnumerable<Notificacion>> GetAllAsync();
        Task<IEnumerable<Notificacion>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Notificacion?> GetByIdAsync(int id);
        Task<IEnumerable<Notificacion>> GetByProyectoAsync(int idProyecto);
        Task<IEnumerable<Notificacion>> GetNoLeidasByProyectoAsync(int idProyecto);
        Task<Notificacion> CreateAsync(Notificacion notificacion);
        Task<bool> MarcarComoLeidaAsync(int id);
        Task<int> MarcarTodasComoLeidasAsync(IEnumerable<int> idsProyectos);
        Task<bool> DeleteAsync(int id);
    }

    public interface IVersionDisenoDao
    {
        Task<IEnumerable<Versiondiseno>> GetAllAsync();
        Task<IEnumerable<Versiondiseno>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Versiondiseno?> GetByIdAsync(int id);
        Task<IEnumerable<Versiondiseno>> GetByProyectoAsync(int idProyecto);
        Task<Versiondiseno?> GetVersionActualAsync(int idProyecto);
        Task<bool> ExistsNumeroVersionAsync(int idProyecto, int numeroVersion);
        Task<Versiondiseno> CreateAsync(Versiondiseno version);
        Task<bool> UpdateAsync(Versiondiseno version);
        Task<bool> MarcarComoActualAsync(int id, int idProyecto);
        Task<bool> DeleteAsync(int id);
    }

    public interface IElementoEstructuralDao
    {
        Task<IEnumerable<Elementoestructural>> GetAllAsync();
        Task<IEnumerable<Elementoestructural>> GetByVersionesAsync(IEnumerable<int> idsVersiones);
        Task<Elementoestructural?> GetByIdAsync(int id);
        Task<IEnumerable<Elementoestructural>> GetByVersionDisenoAsync(int idVersionDiseno);
        Task<Elementoestructural> CreateAsync(Elementoestructural elemento);
        Task<bool> UpdateAsync(Elementoestructural elemento);
        Task<bool> DeleteAsync(int id);
    }

    public interface IModeloImportadoDao
    {
        Task<IEnumerable<Modeloimportado>> GetAllAsync();
        Task<IEnumerable<Modeloimportado>> GetByVersionesAsync(IEnumerable<int> idsVersiones);
        Task<Modeloimportado?> GetByIdAsync(int id);
        Task<IEnumerable<Modeloimportado>> GetByVersionDisenoAsync(int idVersionDiseno);
        Task<Modeloimportado> CreateAsync(Modeloimportado modelo);
        Task<bool> UpdateTransformAsync(Modeloimportado modelo);
        Task<bool> DeleteAsync(int id);
    }
}
