using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class PromocionRepository : IPromocionRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PromocionRepository> _logger;

        public PromocionRepository(AppDbContext context, ILogger<PromocionRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
         public async Task<List<Promocion>> ObtenerPromociones()
        {
            return await _context.Promocion.ToListAsync();
        }
        public async Task<Promocion?> CrearPromocion(Promocion model)
        {
            _context.Promocion.Add(model);
            await _context.SaveChangesAsync();
            return model;
         }
        public async Task<Boolean> existeCodigo(string codigo)
        {
            return await _context.Promocion.AnyAsync(p => p.Codigo == codigo);
         } 
        public async Task<Promocion?> ObtenerPromocionPorId(int id)
        {
            return await _context.Promocion.FindAsync(id);
         }
        public async Task<Promocion?> BuscarPorCodigoAsync(string codigo)
        {
            return await _context.Promocion
                .FirstOrDefaultAsync(p => p.Codigo == codigo);
        } 
        public async Task<Promocion?> EditarPromocion(Promocion model)
        {
            var promocionExistente = await _context.Promocion.FindAsync(model.IdPromocion);
            if (promocionExistente == null)
            {
                return null;
            }
            // Actualizar campos
            promocionExistente.Codigo = model.Codigo;
            promocionExistente.Descripcion = model.Descripcion;
            promocionExistente.PorcentajeDescuento = model.PorcentajeDescuento;
            promocionExistente.FechaInicio = model.FechaInicio;
            promocionExistente.FechaFin = model.FechaFin;
            promocionExistente.Activa = model.Activa;
            promocionExistente.CantidadMaximaUsos = model.CantidadMaximaUsos;

            await _context.SaveChangesAsync();
            return promocionExistente;
         } 
        public async Task<Boolean> EliminarPromocion(int id)
        {
            var promocion = await _context.Promocion.FindAsync(id);
            if (promocion == null)
            {
                return false;
            }
            _context.Promocion.Remove(promocion);
            try
            {
                  await _context.SaveChangesAsync();
               return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                 "Error al eliminar la Promocion con ID {Id}", id);
                return false;
            }
          
         }
        }
}