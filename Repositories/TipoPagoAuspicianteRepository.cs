using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class TipoPagoAuspicianteRepository : ITipoPagoAuspicianteRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TipoPagoAuspicianteRepository> _logger;

        public TipoPagoAuspicianteRepository(AppDbContext context,ILogger<TipoPagoAuspicianteRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
         public async Task<List<TipoPagoAuspiciante>> ObtenerTiposPagoAuspiciante()
        {
            return await _context.TipoPagoAuspiciante.ToListAsync();
        }
        public async Task<TipoPagoAuspiciante?> ObtenerTipoPagoAuspiciantePorId(int id)
        {
            return await _context.TipoPagoAuspiciante.FindAsync(id);
        }
        public async Task<TipoPagoAuspiciante?> CrearTipoPagoAuspiciante(TipoPagoAuspiciante model)
        {
            var tipoPagoAuspiciante = new TipoPagoAuspiciante
            {
                CantidadAuspiciantes = model.CantidadAuspiciantes,
                Precio = model.Precio,
                Activo = model.Activo
            };
            _context.TipoPagoAuspiciante.Add(tipoPagoAuspiciante);
            await _context.SaveChangesAsync();
            return tipoPagoAuspiciante;
        }
        public async Task<TipoPagoAuspiciante?> EditarTipoPagoAuspiciante(TipoPagoAuspiciante model)
        {

            _context.TipoPagoAuspiciante.Update(model);
            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<Boolean> EliminarTipoPagoAuspiciante(int id)
        {
            var tipoPagoAuspicianteExistente = await _context.TipoPagoAuspiciante.FindAsync(id);
            if (tipoPagoAuspicianteExistente == null)
            {
                return false;
            }
            _context.TipoPagoAuspiciante.Remove(tipoPagoAuspicianteExistente);
          try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                 "Error al eliminar el TipoPagoAuspiciante con ID {Id}", id);
                return false;
            }
        }
        public async Task<Boolean> existeCantidadAuspiciantes(int cantidadAuspiciantes)
        {
            return await _context.TipoPagoAuspiciante.AnyAsync(t => t.CantidadAuspiciantes == cantidadAuspiciantes);
        }

    }
}
              