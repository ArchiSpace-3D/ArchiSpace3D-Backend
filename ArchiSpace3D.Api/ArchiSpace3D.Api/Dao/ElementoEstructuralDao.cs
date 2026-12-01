using ArchiSpace3D.Api.Data;
using ArchiSpace3D.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiSpace3D.Api.Dao
{
    public class ElementoEstructuralDao : IElementoEstructuralDao
    {
        private readonly ArchiSpaceContext _context;

        public ElementoEstructuralDao(ArchiSpaceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Elementoestructural>> GetAllAsync() =>
            await _context.Elementoestructurals.AsNoTracking().ToListAsync();

        public async Task<IEnumerable<Elementoestructural>> GetByVersionesAsync(IEnumerable<int> idsVersiones)
        {
            var ids = idsVersiones.Distinct().ToList();
            if (ids.Count == 0) return Array.Empty<Elementoestructural>();

            return await _context.Elementoestructurals
                .AsNoTracking()
                .Where(e => ids.Contains(e.Idversiondiseno))
                .ToListAsync();
        }

        public async Task<Elementoestructural?> GetByIdAsync(int id) =>
            await _context.Elementoestructurals.AsNoTracking().FirstOrDefaultAsync(e => e.Idelementoestructural == id);

        public async Task<IEnumerable<Elementoestructural>> GetByVersionDisenoAsync(int idVersionDiseno) =>
            await _context.Elementoestructurals
                .AsNoTracking()
                .Where(e => e.Idversiondiseno == idVersionDiseno)
                .ToListAsync();

        public async Task<Elementoestructural> CreateAsync(Elementoestructural elemento)
        {
            _context.Elementoestructurals.Add(elemento);
            await _context.SaveChangesAsync();
            return elemento;
        }

        public async Task<bool> UpdateAsync(Elementoestructural elemento)
        {
            var existente = await _context.Elementoestructurals
                .FirstOrDefaultAsync(e => e.Idelementoestructural == elemento.Idelementoestructural);
            if (existente is null) return false;

            existente.Tipo = elemento.Tipo;
            existente.Material = elemento.Material;
            existente.Posicionx = elemento.Posicionx;
            existente.Posiciony = elemento.Posiciony;
            existente.Posicionz = elemento.Posicionz;
            existente.Dimensionancho = elemento.Dimensionancho;
            existente.Dimensionalto = elemento.Dimensionalto;
            existente.Dimensionprofundidad = elemento.Dimensionprofundidad;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _context.Elementoestructurals.FirstOrDefaultAsync(e => e.Idelementoestructural == id);
            if (existente is null) return false;

            _context.Elementoestructurals.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
