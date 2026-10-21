using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Enums;
using InffoEventos.Constants;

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
                .Include(e => e.Notificaciones)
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
       public async Task<List<Evento>> ObtenerEventosPublicadosAsync()
        {
            return await EventosPublicados()
                .Include(e => e.TipoEvento)
                .Include(e => e.Ubicacion)
                .OrderBy(e => e.fechaEvento)
                .ToListAsync();
        }
        public async Task<List<Evento>> ObtenerEventosPublicadosPorTipoAsync(int idTipoEvento)
        {
            return await EventosPublicados()
                .Include(e => e.TipoEvento)
                .Include(e => e.Ubicacion)
                .Where(e => e.idTipoEvento == idTipoEvento)
                .OrderBy(e => e.fechaEvento)
                .ToListAsync();
        }
        public async Task<List<Evento>> ObtenerEventosPublicadosPorProvinciaAsync(
            string provincia)
        {
            return await EventosPublicados()
                .Include(e => e.TipoEvento)
                .Include(e => e.Ubicacion)
                .Where(e => e.Ubicacion != null &&
                            e.Ubicacion.provincia == provincia)
                .OrderBy(e => e.fechaEvento)
                .ToListAsync();
        }
        public async Task<List<Evento>> ObtenerEventosPublicadosPorLocalidadAsync(
            string localidad)
        {
            return await EventosPublicados()
                .Include(e => e.TipoEvento)
                .Include(e => e.Ubicacion)
                .Where(e => e.Ubicacion != null &&
                            e.Ubicacion.ciudad == localidad)
                .OrderBy(e => e.fechaEvento)
                .ToListAsync();
        }

        public async Task<Evento?> ObtenerPorSlugAsync(string slug)
        {
            return await EventosPublicados()
                .Include(e => e.Usuario)
                .Include(e => e.TipoEvento)
                .Include(e => e.Ubicacion)
                .Include(e => e.Auspiciantes)
                .Include(e => e.Notificaciones)
                .FirstOrDefaultAsync(e => e.slug == slug);
        }
        public async Task<List<Evento>> ObtenerEventosAsync()
        {
             return await _context.Evento.ToListAsync();
        }
        public async Task<List<Evento>> ObtenerEventosPorEstadoAsync(EstadoEvento estado)
        {
            return await _context.Evento
                .Where(e => e.estadoEvento == estado)
                .ToListAsync();
        }
        public async Task<List<Evento>> ObtenerEventosVencidosEliminablesAsync()
        {
            var fechaActual = DateTime.Now.Date;
            var fechaLimite = fechaActual.AddDays(-CantidadDias.DiasEliminable);

            return await _context.Evento
                .Where(e =>
                    e.estadoEvento == EstadoEvento.Vencido &&
                    (
                        (e.fechaFinPublicacion.HasValue &&
                        e.fechaFinPublicacion.Value.Date < fechaLimite)
                        ||
                        e.fechaEvento.Date < fechaLimite
                    ))
                .ToListAsync();
        }
       public async Task<Evento?> ObtenerEventoVencidoEliminableAsync(int idEvento)
        {
            var fechaActual = DateTime.Now.Date;
            var fechaLimite = fechaActual.AddDays(-CantidadDias.DiasEliminable);
            return await _context.Evento
                .Include(e => e.Usuario)
                .Where(e =>
                    e.idEvento == idEvento &&
                    e.estadoEvento == EstadoEvento.Vencido &&
                    (
                        (e.fechaFinPublicacion.HasValue &&
                        e.fechaFinPublicacion.Value.Date < fechaLimite)
                        ||
                        e.fechaEvento.Date < fechaLimite
                    ))
                .FirstOrDefaultAsync(e => e.idEvento == idEvento);
        } 
      private IQueryable<Evento> EventosPublicados()
        {
            var ahora = DateTime.Now;
            var hoy = ahora.Date;

            return _context.Evento
                .AsNoTracking()
                .Where(e =>
                    e.estadoEvento == EstadoEvento.Publicado &&
                    e.fechaInicioPublicacion.HasValue &&
                    e.fechaFinPublicacion.HasValue &&
                    e.fechaInicioPublicacion.Value <= ahora &&
                    e.fechaFinPublicacion.Value >= ahora &&
                    e.fechaEvento.Date >= hoy);
        }

        public async Task<List<Evento>> ObtenerEventosPublicadosVencidosPorFechaEventoAsync()
        {
            var fechaActual = DateTime.Now.Date;

            return await _context.Evento
                .Where(e =>
                    e.estadoEvento == EstadoEvento.Publicado &&
                    e.fechaEvento < fechaActual)
                .ToListAsync();
        }

        public async Task<List<Evento>> ObtenerEventosPublicadosVencidosPorFinPublicacionAsync()
        {
            var fechaActual = DateTime.Now.Date;

            return await _context.Evento
                .Where(e =>
                    e.estadoEvento == EstadoEvento.Publicado &&
                    (
                        e.fechaFinPublicacion == null ||
                        e.fechaFinPublicacion.Value.Date < fechaActual
                    ))
                .ToListAsync();
        }
    }
}
