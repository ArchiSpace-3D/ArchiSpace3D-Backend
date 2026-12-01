using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiSpace3D.Api.Dao
{
    public class NotificacionDao : INotificacionDao
    {
        private readonly ArchiSpaceContext _context;

        public NotificacionDao(ArchiSpaceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notificacion>> GetAllAsync() =>
            await _context.Notificacions.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Notificacion>> GetByProyectosAsync(IEnumerable<int> idsProyectos)
        {
            var ids = idsProyectos.Distinct().ToList();
            if (ids.Count == 0) return Array.Empty<Notificacion>();

            return await _context.Notificacions
                .AsNoTracking()
                .Where(n => ids.Contains(n.Idproyecto))
                .OrderByDescending(n => n.Fechaenvio)
                .ToListAsync();
        }

        public async Task<Notificacion?> GetByIdAsync(int id) =>
            await _context.Notificacions.AsNoTracking().FirstOrDefaultAsync(n => n.Idnotificacion == id);

        public async Task<IEnumerable<Notificacion>> GetByProyectoAsync(int idProyecto) =>
            await _context.Notificacions
                .AsNoTracking()
                .Where(n => n.Idproyecto == idProyecto)
                .OrderByDescending(n => n.Fechaenvio)
                .ToListAsync();

        public async Task<IEnumerable<Notificacion>> GetNoLeidasByProyectoAsync(int idProyecto) =>
            await _context.Notificacions
                .AsNoTracking()
                .Where(n => n.Idproyecto == idProyecto && n.Leida != true)
                .OrderByDescending(n => n.Fechaenvio)
                .ToListAsync();

        public async Task<Notificacion> CreateAsync(Notificacion notificacion)
        {
            notificacion.Fechaenvio = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            notificacion.Leida ??= false;

            _context.Notificacions.Add(notificacion);
            await _context.SaveChangesAsync();
            return notificacion;
        }

        public async Task<bool> MarcarComoLeidaAsync(int id)
        {
            var existente = await _context.Notificacions.FirstOrDefaultAsync(n => n.Idnotificacion == id);
            if (existente is null) return false;

            existente.Leida = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> MarcarTodasComoLeidasAsync(IEnumerable<int> idsProyectos)
        {
            var ids = idsProyectos.Distinct().ToList();
            if (ids.Count == 0) return 0;

            var noLeidas = await _context.Notificacions
                .Where(n => ids.Contains(n.Idproyecto) && n.Leida != true)
                .ToListAsync();

            if (noLeidas.Count == 0) return 0;

            foreach (var n in noLeidas) n.Leida = true;
            await _context.SaveChangesAsync();
            return noLeidas.Count;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Notificacions.FirstOrDefaultAsync(n => n.Idnotificacion == id);
            if (existente is null) return false;

            _context.Notificacions.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
