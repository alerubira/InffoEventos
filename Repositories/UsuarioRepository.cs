using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Usuario?> ObtenerUsuarioPorId(int id)
        {
             return await _context.Usuario
                .Include(u => u.Rol)
               .FirstOrDefaultAsync(u => u.idUsuario == id && u.activo);
        }
        public async Task GuardarCambios()
        {
            await _context.SaveChangesAsync();
        }
    }
}