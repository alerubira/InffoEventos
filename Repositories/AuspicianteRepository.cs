using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class AuspicianteRepository : IAuspicianteRepository
    {
        private readonly AppDbContext _context;

        public AuspicianteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Auspiciante> CrearAsync(Auspiciante auspiciante)
        {
            _context.Auspiciante.Add(auspiciante);
             await _context.SaveChangesAsync(); // Aquí EF asigna el ID
              return auspiciante;
           
        }
        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Auspiciante>> ObtenerPorEvento(int idEvento)
        {
            return await _context.Auspiciante
                .Where(a => a.idEvento == idEvento)
                .ToListAsync();
        }
      

        public async Task<Auspiciante?> ObtenerAuspicianteCompleto(int idAuspiciante)
        {
             return await _context.Auspiciante
                .FirstOrDefaultAsync(e => e.idAuspiciante == idAuspiciante);
        }
        public async Task<bool> ActualizarAuspicianteAsync(Auspiciante auspiciante)
        {
            _context.Auspiciante.Update(auspiciante);
            var cambios = await _context.SaveChangesAsync();
            return cambios > 0;
        }
        public async Task<int> ContarAuspiciantesPorEvento(int idEvento)
        {
            return await _context.Auspiciante
                .CountAsync(a => a.idEvento == idEvento);
        }
         public async Task<Boolean> EliminarAuspiciante(int idAuspiciante)
        {
            var auspiciante = await _context.Auspiciante.FindAsync(idAuspiciante);
            if (auspiciante == null)
            {
                return false;
            }
            _context.Auspiciante.Remove(auspiciante);
            return true;
         }
    }
}