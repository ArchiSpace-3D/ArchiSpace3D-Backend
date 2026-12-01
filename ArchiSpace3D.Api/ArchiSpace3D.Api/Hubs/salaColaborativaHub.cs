using ArchiSpace3D.Api.Service;
using ArchiSpace3D.Api.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ArchiSpace3D.Api.Hubs
{
    [Authorize]
    public class SalaColaborativaHub : Hub
    {
        private readonly proyectoServiceImpl _proyectoService;

        public SalaColaborativaHub(proyectoServiceImpl proyectoService)
        {
            _proyectoService = proyectoService;
        }

        public async Task UnirseASala(int idProyecto)
        {
            var idUsuario = Context.User?.GetIdUsuario() ?? 0;
            var rol = Context.User?.GetRol() ?? string.Empty;

            var acceso = await _proyectoService.TieneAccesoAsync(idProyecto, idUsuario, rol);
            if (acceso != true)
                throw new HubException("No tienes permiso para unirte a esta sala.");

            var grupo = idProyecto.ToString();
            await Groups.AddToGroupAsync(Context.ConnectionId, grupo);
            await Clients.OthersInGroup(grupo).SendAsync("UsuarioConectado", Context.ConnectionId);
        }

        public async Task SalirDeSala(int idProyecto)
        {
            var grupo = idProyecto.ToString();
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, grupo);
            await Clients.OthersInGroup(grupo).SendAsync("UsuarioDesconectado", Context.ConnectionId);
        }
    }
}
