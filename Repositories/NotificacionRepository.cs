using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class NotificacionRepository : INotificacionRepository
    {
        private readonly AppDbContext _context;

        public NotificacionRepository(AppDbContext context)
        {
            _context = context;
        }
       
        
        public async Task<Notificacion?> CrearNotificacion(Notificacion model)
        {

            _context.Notificacion.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<Notificacion?> EditarNotificacion(Notificacion model)
        {

            var notificacionExistente = await _context.Notificacion
            .FindAsync(model.idNotificacion);

            if (notificacionExistente == null)
            {
                return null;
            }

            notificacionExistente.mensaje = model.mensaje;

            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<Notificacion?> ObtenerNotificacionPorId(int idNotificacion)
        {
            return await _context.Notificacion
            .FirstOrDefaultAsync(n => n.idNotificacion == idNotificacion);
        }
        public async Task<Boolean> EliminarNotificacion(int idNotificacion)
        {
            var notificacionExistente = await _context.Notificacion.FindAsync(idNotificacion);
            if (notificacionExistente == null)
            {
                return false;
            }

            _context.Notificacion.Remove(notificacionExistente);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Notificacion>> ObtenerNotificacionesPorEvento (int idEvento)
        {
            return await _context.Notificacion
            .Where(n => n.idEvento == idEvento)
            .OrderByDescending(n => n.fecha)
            .ToListAsync();
        }

    }
}
              