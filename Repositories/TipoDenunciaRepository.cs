using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class TipoDenunciaRepository : ITipoDenunciaRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TipoDenunciaRepository> _logger;

        public TipoDenunciaRepository(AppDbContext context, ILogger<TipoDenunciaRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
         public async Task<List<TipoDenuncia>?> ObtenerTiposDenuncia()
        {
            return await _context.TipoDenuncia.ToListAsync();
        }
        public async Task<TipoDenuncia?> ObtenerTipoDenunciaPorId(int id)
        {
            return await _context.TipoDenuncia.FindAsync(id);
        }
        public async Task<TipoDenuncia?> CrearTipoDenuncia(TipoDenuncia model)
        {
            var tipoDenuncia = new TipoDenuncia
            {
                nombre = model.nombre
            };

            _context.TipoDenuncia.Add(tipoDenuncia);
            await _context.SaveChangesAsync();
            return tipoDenuncia;
        }
        public async Task<TipoDenuncia?> EditarTipoDenuncia(TipoDenuncia model)
        {

            _context.TipoDenuncia.Update(model);
            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<Boolean> EliminarTipoDenuncia(int id)
        {
            var tipoDenunciaExistente = await _context.TipoDenuncia.FindAsync(id);
            if (tipoDenunciaExistente == null)
            {
                return false;
            }

            _context.TipoDenuncia.Remove(tipoDenunciaExistente);
            try
            {
            await _context.SaveChangesAsync();
            return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                 "Error al eliminar el Tipo de Denuncia con ID {Id}", id);
                return false;
            }
        }
        public async Task<Boolean> existeNombre(string nombre)
        {
            return await _context.TipoDenuncia.AnyAsync(td => td.nombre == nombre);
        }
        public async Task<bool> ExisteNombreExceptoId(string nombre, int idTipoDenuncia)
        {
            return await _context.TipoDenuncia
                .AnyAsync(t => t.idTipoDenuncia != idTipoDenuncia &&
                            t.nombre.ToLower() == nombre.ToLower());
        }

    }
}
              