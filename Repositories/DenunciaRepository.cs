using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class DenunciaRepository : IDenunciaRepository
    {
        private readonly AppDbContext _context;

        public DenunciaRepository(AppDbContext context)
        {
            _context = context;
        }
      public async Task<List<Denuncia>?> ObtenerDenuncias()
        {
            return await ObtenerConsultaBase()
                .ToListAsync();
        }

        public async Task<List<Denuncia>?> ObtenerDenunciasActivas()
        {
            return await ObtenerConsultaBase()
                .Where(d => d.activa)
                .ToListAsync();
        }

        public async Task<List<Denuncia>?> ObtenerDenunciasInactivas()
        {
            return await ObtenerConsultaBase()
                .Where(d => !d.activa)
                .ToListAsync();
        }

        private IQueryable<Denuncia> ObtenerConsultaBase()
        {
            return _context.Denuncia
                .Include(d => d.TipoDenuncia)
                .Include(d => d.Evento)
                    .ThenInclude(e => e!.Usuario);
        }
        public async Task<Denuncia?> ObtenerDenunciaPorId(int id)
        {
            return await _context.Denuncia
            .Include(d => d.TipoDenuncia)
            .Include(d => d.Evento)
                 .ThenInclude(e => e!.Usuario)
            .FirstOrDefaultAsync(e => e.idDenuncia == id);
        }
        public async Task<Denuncia?> CrearDenuncia(Denuncia model)
        {
            var denuncia = new Denuncia
            {
                idEvento = model.idEvento,
                idTipoDenuncia = model.idTipoDenuncia,
                emailDenunciante = model.emailDenunciante,
                descripcion = model.descripcion,
                fecha = DateTime.Now,
                activa = true
            };

            _context.Denuncia.Add(denuncia);
            await _context.SaveChangesAsync();
            return denuncia;
        }
        public async Task<Denuncia?> EditarDenuncia(Denuncia model)
        {

            _context.Denuncia.Update(model);
            await _context.SaveChangesAsync();
            return model;
        }
        
    }
}
              