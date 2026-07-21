using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class EventoRepository : IEventoRepository
    {
        private readonly AppDbContext _context;

        public EventoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CrearAsync(Evento evento)
        {
            await _context.Evento.AddAsync(evento);
        }

        public async Task<bool> ExisteSlugAsync(string slug)
        {
            return await _context.Evento.AnyAsync(e => e.slug == slug);
        }
        public async Task<List<Evento>> ObtenerPorOrganizador(int idOrganizador)
        {
            return await _context.Evento
           .Where(e => e.idUsuario == idOrganizador).ToListAsync();
        }

        public async Task<Evento?> ObtenerEventoCompleto(int idEvento)
        {
             return await _context.Evento
                .Include(e => e.Usuario)
                .Include(e => e.TipoEvento)
                .Include(e => e.Ubicacion)
                .Include(e => e.Auspiciantes)
                .FirstOrDefaultAsync(e => e.idEvento == idEvento);
        }
        public async Task<bool> ActualizarEventoAsync(Evento evento)
        {
            _context.Evento.Update(evento);
            var cambios = await _context.SaveChangesAsync();
            return cambios > 0;
        }
        public async Task<int> ContarEventosPorUbicacionAsync(int idUbicacion)
        {
            return await _context.Evento
                .CountAsync(e => e.idUbicacion == idUbicacion);
        }
    }
}