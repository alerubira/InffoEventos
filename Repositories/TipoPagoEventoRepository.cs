using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class TipoPagoEventoRepository : ITipoPagoEventoRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TipoPagoEventoRepository> _logger;

        public TipoPagoEventoRepository(AppDbContext context, ILogger<TipoPagoEventoRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
         public async Task<List<TipoPagoEvento>> ObtenerTiposPagoEvento()
        {
            return await _context.TipoPagoEvento.ToListAsync();
        }
        public async Task<TipoPagoEvento?> ObtenerTipoPagoEventoPorId(int id)
        {
            return await _context.TipoPagoEvento.FindAsync(id);
        }
        public async Task<TipoPagoEvento?> CrearTipoPagoEvento(TipoPagoEvento model)
        {
            var tipoPagoEvento = new TipoPagoEvento
            {
                CantidadMeses = model.CantidadMeses,
                Precio = model.Precio,
                Activo = model.Activo
            };
            _context.TipoPagoEvento.Add(tipoPagoEvento);
            await _context.SaveChangesAsync();
            return tipoPagoEvento;
        }
        public async Task<TipoPagoEvento?> EditarTipoPagoEvento(TipoPagoEvento model)
        {

            _context.TipoPagoEvento.Update(model);
            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<Boolean> EliminarTipoPagoEvento(int id)
        {
            var tipoPagoEventoExistente = await _context.TipoPagoEvento.FindAsync(id);
            if (tipoPagoEventoExistente == null)
            {
                return false;
            }

            _context.TipoPagoEvento.Remove(tipoPagoEventoExistente);
            try
            {
                 await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                 "Error al eliminar el TipoPagoEvento con ID {Id}", id);
                return false;
            }
           
        }
        public async Task<Boolean> existeCantidadMeses(int cantidadMeses)
        {
            return await _context.TipoPagoEvento.AnyAsync(t => t.CantidadMeses == cantidadMeses);
        }

    }
}
              