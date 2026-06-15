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
            return await _context.Evento.Where(e => e.idUsuario == idOrganizador).ToListAsync();
        }
    }
}