using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class TipoDenunciaRepository : ITipoDenunciaRepository
    {
        private readonly AppDbContext _context;

        public TipoDenunciaRepository(AppDbContext context)
        {
            _context = context;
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
            await _context.SaveChangesAsync();
            return true;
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
              