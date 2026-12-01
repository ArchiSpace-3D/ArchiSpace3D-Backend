using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiSpace3D.Api.Dao
{
    public class ProyectoDao : IProyectoDao
    {
        private readonly ArchiSpaceContext _context;

        public ProyectoDao(ArchiSpaceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Proyecto>> GetAllAsync() =>
            await _context.Proyectos.AsNoTracking().ToListAsync();

        public async Task<Proyecto?> GetByIdAsync(int id) =>
            await _context.Proyectos.AsNoTracking().FirstOrDefaultAsync(p => p.Idproyecto == id);

        public async Task<IEnumerable<Proyecto>> GetByClienteAsync(int idCliente) =>
            await _context.Proyectos.AsNoTracking().Where(p => p.Idcliente == idCliente).ToListAsync();

        public async Task<IEnumerable<Proyecto>> GetByArquitectoAsync(int idArquitecto) =>
            await _context.Proyectos.AsNoTracking().Where(p => p.Idarquitecto == idArquitecto).ToListAsync();

        public async Task<bool> ExistsByCodigoSalaActivaAsync(string codigoSala) =>
            await _context.Proyectos.AsNoTracking().AnyAsync(p => p.Codigosalaactiva == codigoSala);

        public async Task<Proyecto> CreateAsync(Proyecto proyecto)
        {
            var ahora = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            proyecto.Fechacreacion = ahora;
            proyecto.Fechaactualizacion = ahora;
            _context.Proyectos.Add(proyecto);
            await _context.SaveChangesAsync();
            return proyecto;
        }

        public async Task<bool> UpdateAsync(Proyecto proyecto)
        {
            var existente = await _context.Proyectos.FirstOrDefaultAsync(p => p.Idproyecto == proyecto.Idproyecto);
            if (existente is null) return false;

            existente.Nombre = proyecto.Nombre;
            existente.Descripcion = proyecto.Descripcion;
            existente.Ubicacion = proyecto.Ubicacion;
            existente.Presupuesto = proyecto.Presupuesto;
            existente.Estado = proyecto.Estado;
            if (proyecto.Idcliente.HasValue)
            {
                existente.Idcliente = proyecto.Idcliente.Value <= 0 ? null : proyecto.Idcliente;
            }
            if (!string.IsNullOrEmpty(proyecto.Imagenurl))
            {
                existente.Imagenurl = proyecto.Imagenurl;
            }
            existente.Fechaactualizacion = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Proyectos.FirstOrDefaultAsync(p => p.Idproyecto == id);
            if (existente is null) return false;

            _context.Sugerencias.RemoveRange(_context.Sugerencias.Where(s => s.Idproyecto == id));
            _context.Medicions.RemoveRange(_context.Medicions.Where(m => m.Idproyecto == id));
            _context.Espaciofisicos.RemoveRange(_context.Espaciofisicos.Where(e => e.Idproyecto == id));
            _context.Notificacions.RemoveRange(_context.Notificacions.Where(n => n.Idproyecto == id));
            _context.Invitacions.RemoveRange(_context.Invitacions.Where(i => i.Idproyecto == id));

            var versiones = await _context.Versiondisenos.Where(v => v.Idproyecto == id).ToListAsync();
            var idsVersiones = versiones.Select(v => v.Idversiondiseno).ToList();
            if (idsVersiones.Count > 0)
            {
                _context.Elementoestructurals.RemoveRange(_context.Elementoestructurals.Where(e => idsVersiones.Contains(e.Idversiondiseno)));
                _context.Modeloimportados.RemoveRange(_context.Modeloimportados.Where(m => idsVersiones.Contains(m.Idversiondiseno)));
            }
            _context.Versiondisenos.RemoveRange(versiones);

            _context.Proyectos.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivarSalaAsync(int idProyecto, string codigo)
        {
            var existente = await _context.Proyectos.FirstOrDefaultAsync(p => p.Idproyecto == idProyecto);
            if (existente is null) return false;

            var codigoNorm = codigo.Trim().ToUpperInvariant();
            var ahora = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

            existente.Codigosalaactiva = codigoNorm;
            existente.Fechaaperturasala ??= ahora;
            existente.Fechaactualizacion = ahora;

            if (existente.Idarquitecto.HasValue && existente.Idarquitecto.Value > 0)
            {
                var invExistente = await _context.Invitacions
                    .FirstOrDefaultAsync(i => i.Codigo.ToUpper() == codigoNorm);

                if (invExistente is null)
                {
                    _context.Invitacions.Add(new Invitacion
                    {
                        Idproyecto = idProyecto,
                        Idarquitecto = existente.Idarquitecto.Value,
                        Codigo = codigoNorm,
                        Fechacreacion = ahora,
                        Usada = false
                    });
                }
                else if (invExistente.Idproyecto == idProyecto && invExistente.Usada == true)
                {
                    invExistente.Usada = false;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarImagenAsync(int idProyecto, string imagenUrl)
        {
            var existente = await _context.Proyectos.FirstOrDefaultAsync(p => p.Idproyecto == idProyecto);
            if (existente is null) return false;

            existente.Imagenurl = imagenUrl;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
