using ArchiSpace3D.Api.Dao;
using ArchiSpace3D.Api.Hubs;
using ArchiSpace3D.Api.Models;
using Microsoft.AspNetCore.SignalR;

namespace ArchiSpace3D.Api.Service
{
    public class NotificacionService : INotificacionService
    {
        private readonly INotificacionDao _dao;
        private readonly IProyectoDao _proyectoDao;
        private readonly IUsuarioDao _usuarioDao;
        private readonly IHubContext<SalaColaborativaHub> _hubContext;
        private readonly IPushNotificationService _pushService;

        public NotificacionService(
            INotificacionDao dao,
            IProyectoDao proyectoDao,
            IUsuarioDao usuarioDao,
            IHubContext<SalaColaborativaHub> hubContext,
            IPushNotificationService pushService)
        {
            _dao = dao;
            _proyectoDao = proyectoDao;
            _usuarioDao = usuarioDao;
            _hubContext = hubContext;
            _pushService = pushService;
        }

        public Task<IEnumerable<Notificacion>> GetAllAsync() => _dao.GetAllAsync();

        public Task<IEnumerable<Notificacion>> GetByProyectosAsync(IEnumerable<int> idsProyectos) =>
            _dao.GetByProyectosAsync(idsProyectos);

        public Task<Notificacion?> GetByIdAsync(int id) => _dao.GetByIdAsync(id);

        public Task<IEnumerable<Notificacion>> GetByProyectoAsync(int idProyecto) =>
            _dao.GetByProyectoAsync(idProyecto);

        public Task<IEnumerable<Notificacion>> GetNoLeidasByProyectoAsync(int idProyecto) =>
            _dao.GetNoLeidasByProyectoAsync(idProyecto);

        public async Task<Notificacion> CrearAsync(Notificacion notificacion)
        {
            var creada = await _dao.CreateAsync(notificacion);
            await EmpujarEnVivoAsync(creada);
            await EmpujarPushAsync(creada);
            return creada;
        }

        public Task<bool> MarcarComoLeidaAsync(int id) => _dao.MarcarComoLeidaAsync(id);

        public Task<int> MarcarTodasComoLeidasAsync(IEnumerable<int> idsProyectos) =>
            _dao.MarcarTodasComoLeidasAsync(idsProyectos);

        public Task<bool> EliminarAsync(int id) => _dao.DeleteAsync(id);

        public Task NotificarCambioAsync(int idProyecto, string tipo, string mensaje, int? idVersionDiseno = null)
        {
            var notificacion = new Notificacion
            {
                Idproyecto = idProyecto,
                Idversiondiseno = idVersionDiseno,
                Tipo = tipo,
                Mensaje = mensaje
            };
            return CrearAsync(notificacion);
        }

        private Task EmpujarEnVivoAsync(Notificacion notificacion) =>
            _hubContext.Clients.Group(notificacion.Idproyecto.ToString()).SendAsync("NuevaNotificacion", notificacion);

        private async Task EmpujarPushAsync(Notificacion notificacion)
        {
            var proyecto = await _proyectoDao.GetByIdAsync(notificacion.Idproyecto);
            if (proyecto is null) return;

            bool esEventoParaArquitecto = string.Equals(notificacion.Tipo, "nueva_sugerencia", StringComparison.OrdinalIgnoreCase);
            int? idDestinatario = esEventoParaArquitecto ? proyecto.Idarquitecto : proyecto.Idcliente;
            if (!idDestinatario.HasValue || idDestinatario.Value <= 0) return;

            var destinatario = await _usuarioDao.GetByIdAsync(idDestinatario.Value);
            if (destinatario is null || string.IsNullOrEmpty(destinatario.Fcmtoken)) return;

            await _pushService.EnviarNotificacionAsync(
                destinatario.Fcmtoken,
                titulo: proyecto.Nombre,
                cuerpo: notificacion.Mensaje,
                data: new Dictionary<string, string>
                {
                    { "idProyecto", notificacion.Idproyecto.ToString() },
                    { "tipo", notificacion.Tipo ?? string.Empty }
                });
        }
    }
}
