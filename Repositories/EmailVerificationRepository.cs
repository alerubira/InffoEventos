using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class EmailVerificationRepository : IEmailVerificationRepository
    {
        private readonly AppDbContext _context;

        public EmailVerificationRepository(AppDbContext context)
        {
            _context = context;
        }

        // -----------------------
        // GUARDAR CÓDIGO
        // -----------------------

        public async Task GuardarCodigo(EmailVerificationCode entity)
        {
            await _context.EmailVerificationCodes.AddAsync(entity);
             await _context.SaveChangesAsync();
        }

        // -----------------------
        // OBTENER CÓDIGO VÁLIDO
        // -----------------------

        public async Task<EmailVerificationCode?> ObtenerCodigo(string email, string codigo)
        {
            return await _context.EmailVerificationCodes
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.Codigo == codigo &&
                    !x.Usado &&
                    x.Expiracion > DateTime.UtcNow
                );
        }

        // -----------------------
        // GUARDAR CAMBIOS
        // -----------------------

        public async Task GuardarCambios()
        {
            await _context.SaveChangesAsync();
        }
    }
}