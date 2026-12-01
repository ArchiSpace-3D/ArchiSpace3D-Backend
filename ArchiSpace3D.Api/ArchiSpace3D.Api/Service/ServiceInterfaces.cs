using ArchiSpace3D.Api.Dtos;
using ArchiSpace3D.Api.Models;
using Microsoft.AspNetCore.Http;

namespace ArchiSpace3D.Api.Service
{
    public interface IAuthService
    {
        Task<(string Token, Usuario Usuario)> LoginAsync(string email, string contrasena);
    }

    public interface IUsuarioService
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario> RegistrarAsync(Usuario usuario);
        Task<Usuario?> LoginAsync(string email, string password);
        Task<bool> ActualizarAsync(Usuario usuario);
        Task<bool> EliminarAsync(int id);
        Task<string?> ValidarTokenSupabaseAsync(string accessToken);
        Task<Usuario> LoginOrRegistrarGoogleAsync(string email);
        Task<bool> ActualizarPerfilAsync(ActualizarUsuarioDto dto);
        Task<bool> ActualizarFcmTokenAsync(int idUsuario, string token);
    }

    public interface IProyectoService
    {
        Task<IEnumerable<Proyecto>> GetAllAsync();
        Task<Proyecto?> GetByIdAsync(int id);
        Task<IEnumerable<Proyecto>> GetByArquitectoAsync(int idArquitecto);
        Task<IEnumerable<Proyecto>> GetByClienteAsync(int idCliente);
        Task<Proyecto> CrearAsync(Proyecto proyecto);
        Task<bool> ActualizarAsync(Proyecto proyecto);
        Task<bool> EliminarAsync(int id);
        Task<bool?> TieneAccesoAsync(int idProyecto, int idUsuario, string rol);
        Task<(bool Success, string Codigo)> ActivarSalaAsync(int idProyecto);
        Task<bool> ActualizarImagenAsync(int idProyecto, string imagenUrl);
        Task<Versiondiseno> GuardarPlanoAsync(int idProyecto, string planJson);
        Task<List<ProyectoResumenDto>> GetResumenByUsuarioAsync(int idUsuario, bool esArquitecto);
    }

    public interface ISugerenciaService
    {
        Task<IEnumerable<Sugerencia>> GetByProyectoAsync(int idProyecto);
        Task<Sugerencia?> GetByIdAsync(int id);
        Task<Sugerencia> CrearAsync(Sugerencia sugerencia);
        Task<bool> ActualizarEstadoAsync(int id, string estado);
        Task<bool> ActualizarImagenAsync(int id, string imagenUrl);
        Task<bool> EliminarAsync(int id);
    }

    public interface IMedicionService
    {
        Task<IEnumerable<Medicion>> GetAllAsync();
        Task<IEnumerable<Medicion>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Medicion?> GetByIdAsync(int id);
        Task<IEnumerable<Medicion>> GetByProyectoAsync(int idProyecto);
        Task<Medicion> CreateAsync(Medicion medicion);
        Task<bool> DeleteAsync(int id);
    }

    public interface IEspacioFisicoService
    {
        Task<IEnumerable<Espaciofisico>> GetAllAsync();
        Task<IEnumerable<Espaciofisico>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Espaciofisico?> GetByIdAsync(int id);
        Task<Espaciofisico?> GetByProyectoAsync(int idProyecto);
        Task<IEnumerable<Espaciofisico>> GetListByProyectoAsync(int idProyecto);
        Task<Espaciofisico> CrearAsync(Espaciofisico espacio);
        Task<bool> ActualizarAsync(Espaciofisico espacio);
        Task<bool> EliminarAsync(int id);
    }

    public interface IInvitacionService
    {
        Task<IEnumerable<Invitacion>> GetAllAsync();
        Task<Invitacion?> GetByIdAsync(int id);
        Task<Invitacion?> GetByCodigoAsync(string codigo);
        Task<IEnumerable<Invitacion>> GetByProyectoAsync(int idProyecto);
        Task<IEnumerable<Invitacion>> GetByArquitectoAsync(int idArquitecto);
        Task<Invitacion> CrearAsync(Invitacion invitacion);
        Task<bool> UsarInvitacionAsync(string codigo, int idClienteUsado);
        Task<bool> EliminarAsync(int id);
    }

    public interface INotificacionService
    {
        Task<IEnumerable<Notificacion>> GetAllAsync();
        Task<IEnumerable<Notificacion>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Notificacion?> GetByIdAsync(int id);
        Task<IEnumerable<Notificacion>> GetByProyectoAsync(int idProyecto);
        Task<IEnumerable<Notificacion>> GetNoLeidasByProyectoAsync(int idProyecto);
        Task<Notificacion> CrearAsync(Notificacion notificacion);
        Task<bool> MarcarComoLeidaAsync(int id);
        Task<int> MarcarTodasComoLeidasAsync(IEnumerable<int> idsProyectos);
        Task<bool> EliminarAsync(int id);
        Task NotificarCambioAsync(int idProyecto, string tipo, string mensaje, int? idVersionDiseno = null);
    }

    public interface IVersionDisenoService
    {
        Task<IEnumerable<Versiondiseno>> GetAllAsync();
        Task<IEnumerable<Versiondiseno>> GetByProyectosAsync(IEnumerable<int> idsProyectos);
        Task<Versiondiseno?> GetByIdAsync(int id);
        Task<IEnumerable<Versiondiseno>> GetByProyectoAsync(int idProyecto);
        Task<Versiondiseno?> GetVersionActualAsync(int idProyecto);
        Task<Versiondiseno> CrearAsync(Versiondiseno version);
        Task<bool> ActualizarAsync(Versiondiseno version);
        Task<bool> MarcarComoActualAsync(int id, int idProyecto);
        Task<bool> EliminarAsync(int id);
    }

    public interface IElementoEstructuralService
    {
        Task<IEnumerable<Elementoestructural>> GetAllAsync();
        Task<IEnumerable<Elementoestructural>> GetByVersionesAsync(IEnumerable<int> idsVersiones);
        Task<Elementoestructural?> GetByIdAsync(int id);
        Task<IEnumerable<Elementoestructural>> GetByVersionDisenoAsync(int idVersionDiseno);
        Task<Elementoestructural> CrearAsync(Elementoestructural elemento);
        Task<bool> ActualizarAsync(Elementoestructural elemento);
        Task<bool> EliminarAsync(int id);
    }

    public interface IModeloImportadoService
    {
        Task<IEnumerable<Modeloimportado>> GetAllAsync();
        Task<IEnumerable<Modeloimportado>> GetByVersionesAsync(IEnumerable<int> idsVersiones);
        Task<Modeloimportado?> GetByIdAsync(int id);
        Task<IEnumerable<Modeloimportado>> GetByVersionDisenoAsync(int idVersionDiseno);
        Task<Modeloimportado> CrearAsync(Modeloimportado modelo);
        Task<bool> ActualizarTransformAsync(Modeloimportado modelo);
        Task<bool> EliminarAsync(int id);
    }

    public interface IPushNotificationService
    {
        Task EnviarNotificacionAsync(string token, string titulo, string cuerpo, Dictionary<string, string>? data = null);
    }

    public interface ISupabaseStorageService
    {
        Task<(bool Success, string UrlOrError)> SubirImagenAsync(string bucket, string prefix, int entityId, IFormFile file);
    }
}
