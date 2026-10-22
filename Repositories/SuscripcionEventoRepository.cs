using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.ViewModels;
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

        public async Task VincularSuscriptorAsync(
            SuscripcionEventoVM suscripcion)
        {
            var emailNormalizado =
                suscripcion.Email.Trim().ToLowerInvariant();

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var suscriptor = await _context.Suscriptor
                    .FirstOrDefaultAsync(s =>
                        s.email.ToLower() == emailNormalizado);

                if (suscriptor == null)
                {
                    suscriptor = new Suscriptor
                    {
                        email = emailNormalizado
                    };

                    await _context.Suscriptor.AddAsync(suscriptor);
                }

                var yaEstaVinculado =
                    suscriptor.idSuscriptor != 0 &&
                    await _context.SuscriptorEvento
                        .AnyAsync(se =>
                            se.idSuscriptor == suscriptor.idSuscriptor &&
                            se.idEvento == suscripcion.IdEvento);

                if (!yaEstaVinculado)
                {
                    await _context.SuscriptorEvento.AddAsync(
                        new SuscriptorEvento
                        {
                            Suscriptor = suscriptor,
                            idEvento = suscripcion.IdEvento
                        });
                }

                var yaTieneEstaSuscripcionPush =
                    suscriptor.idSuscriptor != 0 &&
                    await _context.SuscripcionPush
                        .AnyAsync(sp =>
                            sp.idSuscriptor == suscriptor.idSuscriptor &&
                            sp.endpoint == suscripcion.Endpoint);

                if (!yaTieneEstaSuscripcionPush)
                {
                    await _context.SuscripcionPush.AddAsync(
                        new SuscripcionPush
                        {
                            Suscriptor = suscriptor,
                            endpoint = suscripcion.Endpoint,
                            p256dh = suscripcion.P256dh,
                            auth = suscripcion.Auth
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
        public async Task<List<SuscripcionPush>> ObtenerSuscripcionesPushPorEventoAsync(
            int idEvento)
        {
            return await _context.SuscriptorEvento
                .Where(se => se.idEvento == idEvento)
                .SelectMany(se => se.Suscriptor!.SuscripcionesPush)
                .ToListAsync();
        }
        public async Task EliminarSuscripcionPushAsync(int idSuscripcionPush)
        {
            var suscripcion = await _context.SuscripcionPush
                .FindAsync(idSuscripcionPush);

            if (suscripcion != null)
            {
                _context.SuscripcionPush.Remove(suscripcion);
                await _context.SaveChangesAsync();
            }
        }
    }
}
