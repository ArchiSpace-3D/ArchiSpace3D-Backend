using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Dtos;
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
            bool existe = await _context.Proyectos.AsNoTracking().AnyAsync(p => p.Idproyecto == id);
            if (!existe) return false;

            await using var tx = await _context.Database.BeginTransactionAsync();

            var idsVersiones = await _context.Versiondisenos
                .AsNoTracking()
                .Where(v => v.Idproyecto == id)
                .Select(v => v.Idversiondiseno)
                .ToListAsync();

            if (idsVersiones.Count > 0)
            {
                await _context.Elementoestructurals.Where(e => idsVersiones.Contains(e.Idversiondiseno)).ExecuteDeleteAsync();
                await _context.Modeloimportados.Where(m => idsVersiones.Contains(m.Idversiondiseno)).ExecuteDeleteAsync();
                await _context.Notificacions.Where(n => n.Idversiondiseno.HasValue && idsVersiones.Contains(n.Idversiondiseno.Value)).ExecuteDeleteAsync();
            }

            await _context.Notificacions.Where(n => n.Idproyecto == id).ExecuteDeleteAsync();
            await _context.Sugerencias.Where(s => s.Idproyecto == id).ExecuteDeleteAsync();
            await _context.Medicions.Where(m => m.Idproyecto == id).ExecuteDeleteAsync();
            await _context.Espaciofisicos.Where(e => e.Idproyecto == id).ExecuteDeleteAsync();
            await _context.Invitacions.Where(i => i.Idproyecto == id).ExecuteDeleteAsync();
            await _context.Versiondisenos.Where(v => v.Idproyecto == id).ExecuteDeleteAsync();
            await _context.Proyectos.Where(p => p.Idproyecto == id).ExecuteDeleteAsync();

            await tx.CommitAsync();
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

        public async Task<Versiondiseno> GuardarPlanoAtomicoAsync(int idProyecto, string planJson)
        {
            await using var tx = await _context.Database.BeginTransactionAsync();
            var ahora = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

            var versiones = await _context.Versiondisenos
                .Where(v => v.Idproyecto == idProyecto)
                .ToListAsync();

            int nextVersion = versiones.Count > 0 ? versiones.Max(v => v.Numeroversion) + 1 : 1;
            foreach (var v in versiones.Where(v => v.Esactual == true))
                v.Esactual = false;

            var nuevaVersion = new Versiondiseno
            {
                Idproyecto = idProyecto,
                Numeroversion = nextVersion,
                Esactual = true,
                Fechacreacion = ahora,
                Puntosreferencia = planJson
            };
            _context.Versiondisenos.Add(nuevaVersion);

            var espacioCad = await _context.Espaciofisicos
                .FirstOrDefaultAsync(e => e.Idproyecto == idProyecto &&
                    (e.Descripcion == "__PLANO_CAD__" || string.IsNullOrWhiteSpace(e.Descripcion)));

            if (espacioCad is not null)
            {
                espacioCad.Descripcion = "__PLANO_CAD__";
                espacioCad.Puntosreferencia = planJson;
                espacioCad.Fechacaptura = ahora;
            }
            else
            {
                _context.Espaciofisicos.Add(new Espaciofisico
                {
                    Idproyecto = idProyecto,
                    Descripcion = "__PLANO_CAD__",
                    Puntosreferencia = planJson,
                    Fechacaptura = ahora
                });
            }

            var proyecto = await _context.Proyectos.FirstOrDefaultAsync(p => p.Idproyecto == idProyecto);
            if (proyecto is not null)
                proyecto.Fechaactualizacion = ahora;

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return nuevaVersion;
        }

        public async Task<List<ProyectoResumenDto>> GetResumenByUsuarioAsync(int idUsuario, bool esArquitecto)
        {
            var proyectos = await _context.Proyectos
                .AsNoTracking()
                .Where(p => esArquitecto ? p.Idarquitecto == idUsuario : p.Idcliente == idUsuario)
                .OrderByDescending(p => p.Idproyecto)
                .ToListAsync();

            if (proyectos.Count == 0) return new List<ProyectoResumenDto>();

            var ids = proyectos.Select(p => p.Idproyecto).ToList();

            var medCounts = await _context.Medicions
                .AsNoTracking()
                .Where(m => ids.Contains(m.Idproyecto))
                .GroupBy(m => m.Idproyecto)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count);

            var sugs = await _context.Sugerencias
                .AsNoTracking()
                .Where(s => ids.Contains(s.Idproyecto))
                .Select(s => new { s.Idproyecto, s.Estado })
                .ToListAsync();

            var sugGroups = sugs.GroupBy(s => s.Idproyecto).ToDictionary(g => g.Key, g => g.ToList());

            return proyectos.Select(p =>
            {
                medCounts.TryGetValue(p.Idproyecto, out int nMeds);
                sugGroups.TryGetValue(p.Idproyecto, out var listSugs);
                int nSugs = listSugs?.Count ?? 0;
                int aprobadas = listSugs?.Count(s =>
                    string.Equals(s.Estado, "Aprobada", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(s.Estado, "Aprobado", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(s.Estado, "Implementado", StringComparison.OrdinalIgnoreCase)) ?? 0;
                int rechazadas = listSugs?.Count(s =>
                    string.Equals(s.Estado, "Rechazada", StringComparison.OrdinalIgnoreCase)) ?? 0;

                return new ProyectoResumenDto
                {
                    Idproyecto = p.Idproyecto,
                    Idarquitecto = p.Idarquitecto,
                    Idcliente = p.Idcliente,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Ubicacion = p.Ubicacion,
                    Estado = p.Estado,
                    Presupuesto = p.Presupuesto,
                    Codigosalaactiva = p.Codigosalaactiva,
                    Fechaaperturasala = p.Fechaaperturasala,
                    Fechacreacion = p.Fechacreacion,
                    Imagenurl = p.Imagenurl,
                    MedicionesCount = nMeds,
                    SugerenciasCount = nSugs,
                    SugerenciasAprobadas = aprobadas,
                    SugerenciasPendientes = Math.Max(0, nSugs - aprobadas - rechazadas)
                };
            }).ToList();
        }
    }
}
