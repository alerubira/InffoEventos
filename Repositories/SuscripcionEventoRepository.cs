using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class SuscripcionEventoRepository : ISuscripcionEventoRepository
    {
        private readonly AppDbContext _context;

        public SuscripcionEventoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task VincularSuscriptorAsync(string email, int idEvento)
        {
            var emailNormalizado = email.Trim().ToLowerInvariant();

            await using var transaccion = await _context.Database.BeginTransactionAsync();

            try
            {
                var suscriptor = await _context.Suscriptor
                    .FirstOrDefaultAsync(s => s.email.ToLower() == emailNormalizado);

                if (suscriptor == null)
                {
                    suscriptor = new Suscriptor { email = emailNormalizado };
                    await _context.Suscriptor.AddAsync(suscriptor);
                }

                var yaEstaVinculado = suscriptor.idSuscriptor != 0 &&
                    await _context.SuscriptorEvento
                        .AnyAsync(se => se.idSuscriptor == suscriptor.idSuscriptor &&
                                        se.idEvento == idEvento);

                if (!yaEstaVinculado)
                {
                    await _context.SuscriptorEvento.AddAsync(new SuscriptorEvento
                    {
                        Suscriptor = suscriptor,
                        idEvento = idEvento
                    });
                }

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        public async Task<List<string>> ObtenerEmailsPorEventoAsync(int idEvento)
        {
            return await _context.SuscriptorEvento
                .Where(se => se.idEvento == idEvento)
                .Select(se => se.Suscriptor!.email)
                .Distinct()
                .ToListAsync();
        }
    }
}
