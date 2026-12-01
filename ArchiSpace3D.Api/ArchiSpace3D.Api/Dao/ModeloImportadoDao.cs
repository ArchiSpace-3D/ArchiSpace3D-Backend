using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiSpace3D.Api.Dao
{
    public class ModeloImportadoDao : IModeloImportadoDao
    {
        private readonly ArchiSpaceContext _context;

        public ModeloImportadoDao(ArchiSpaceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Modeloimportado>> GetAllAsync() =>
            await _context.Modeloimportados.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Modeloimportado>> GetByVersionesAsync(IEnumerable<int> idsVersiones)
        {
            var ids = idsVersiones.Distinct().ToList();
            if (ids.Count == 0) return Array.Empty<Modeloimportado>();

            return await _context.Modeloimportados
                .AsNoTracking()
                .Where(m => ids.Contains(m.Idversiondiseno))
                .ToListAsync();
        }

        public async Task<Modeloimportado?> GetByIdAsync(int id) =>
            await _context.Modeloimportados.AsNoTracking().FirstOrDefaultAsync(m => m.Idmodeloimportado == id);

        public async Task<IEnumerable<Modeloimportado>> GetByVersionDisenoAsync(int idVersionDiseno) =>
            await _context.Modeloimportados
                .AsNoTracking()
                .Where(m => m.Idversiondiseno == idVersionDiseno)
                .ToListAsync();

        public async Task<Modeloimportado> CreateAsync(Modeloimportado modelo)
        {
            modelo.Fechaimportacion = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            _context.Modeloimportados.Add(modelo);
            await _context.SaveChangesAsync();
            return modelo;
        }

        public async Task<bool> UpdateTransformAsync(Modeloimportado modelo)
        {
            var existente = await _context.Modeloimportados
                .FirstOrDefaultAsync(m => m.Idmodeloimportado == modelo.Idmodeloimportado);
            if (existente is null) return false;

            existente.Posicionx = modelo.Posicionx;
            existente.Posiciony = modelo.Posiciony;
            existente.Posicionz = modelo.Posicionz;
            existente.Rotacionx = modelo.Rotacionx;
            existente.Rotaciony = modelo.Rotaciony;
            existente.Rotacionz = modelo.Rotacionz;
            existente.Escalax = modelo.Escalax;
            existente.Escalay = modelo.Escalay;
            existente.Escalaz = modelo.Escalaz;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Modeloimportados.FirstOrDefaultAsync(m => m.Idmodeloimportado == id);
            if (existente is null) return false;

            _context.Modeloimportados.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
