using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiSpace3D.Api.Dao
{
    public class sugerenciaDAO : sugerenciaDAOImpl
    {
        private readonly ArchiSpaceContext _context;

        public sugerenciaDAO(ArchiSpaceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Sugerencia>> GetByProyectoAsync(int idProyecto)
        {
            return await _context.Sugerencias
                .AsNoTracking()
                .Where(s => s.Idproyecto == idProyecto)
                .OrderByDescending(s => s.Fechacreacion)
                .ToListAsync();
        }

        public async Task<Sugerencia?> GetByIdAsync(int id)
        {
            return await _context.Sugerencias
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Idsugerencia == id);
        }

        public async Task<Sugerencia> CreateAsync(Sugerencia sugerencia)
        {
            sugerencia.Fechacreacion = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            sugerencia.Estado = string.IsNullOrWhiteSpace(sugerencia.Estado) ? "Pendiente" : sugerencia.Estado.Trim();

            _context.Sugerencias.Add(sugerencia);
            await _context.SaveChangesAsync();
            return sugerencia;
        }

        public async Task<Sugerencia?> UpdateEstadoAsync(int id, string estado)
        {
            var existente = await _context.Sugerencias.FirstOrDefaultAsync(s => s.Idsugerencia == id);
            if (existente is null) return null;

            existente.Estado = estado.Trim();
            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<Sugerencia?> UpdateImagenAsync(int id, string imagenUrl)
        {
            var existente = await _context.Sugerencias.FirstOrDefaultAsync(s => s.Idsugerencia == id);
            if (existente is null) return null;

            existente.Imagenurl = imagenUrl;
            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Sugerencias.FirstOrDefaultAsync(s => s.Idsugerencia == id);
            if (existente is null) return false;

            _context.Sugerencias.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
