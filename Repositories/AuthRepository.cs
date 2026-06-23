using InffoEventos.Data;
using InffoEventos.Models;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        // -----------------------
        // USUARIO
        // -----------------------

        public async Task<Usuario?> ObtenerUsuarioPorEmail(string email)
        {
            return await _context.Usuario
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.email == email&&u.activo);
        }

        public async Task<Usuario?> ObtenerUsuarioPorId(int id)
        {
            return await _context.Usuario
                .FirstOrDefaultAsync(u => u.idUsuario == id && u.activo);
        }

        public async Task<bool> ExisteEmail(string email)
        {
            return await _context.Usuario
                .AnyAsync(u => u.email == email && u.activo);
        }

        public async Task AgregarUsuario(Usuario usuario)
        {
            await _context.Usuario.AddAsync(usuario);
        }

        // -----------------------
        // TOKEN RECUPERACIÓN
        // -----------------------

        public async Task AgregarTokenRecuperacion(PasswordResetToken token)
        {
            await _context.PasswordResetTokens.AddAsync(token);
        }

        public async Task<PasswordResetToken?> ObtenerTokenValido(string token)
        {
            return await _context.PasswordResetTokens
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t =>
                    t.Token == token &&
                    !t.Usado &&
                    t.Expiration > DateTime.UtcNow);
        }

        public Task MarcarTokenComoUsado(PasswordResetToken token)
        {
            token.Usado = true;
            _context.PasswordResetTokens.Update(token);
             return Task.CompletedTask;
        }

        // -----------------------
        // PERSISTENCIA
        // -----------------------

        public async Task GuardarCambios()
        {
            await _context.SaveChangesAsync();
        }
    }
}