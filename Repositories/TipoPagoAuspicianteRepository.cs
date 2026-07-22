using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class TipoPagoAuspicianteRepository : ITipoPagoAuspicianteRepository
    {
        private readonly AppDbContext _context;

        public TipoPagoAuspicianteRepository(AppDbContext context)
        {
            _context = context;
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
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Boolean> existeCantidadAuspiciantes(int cantidadAuspiciantes)
        {
            return await _context.TipoPagoAuspiciante.AnyAsync(t => t.CantidadAuspiciantes == cantidadAuspiciantes);
        }

    }
}
              