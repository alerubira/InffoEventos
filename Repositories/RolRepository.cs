using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RolRepository> _logger;

        public RolRepository(AppDbContext context, ILogger<RolRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
         public async Task<List<Rol>?> ObtenerRoles()
        {
            return await _context.Rol.ToListAsync();
        }
        public async Task<Rol?> ObtenerRolPorId(int id)
        {
            return await _context.Rol.FindAsync(id);
        }
        public async Task<Rol?> CrearRol(Rol model)
        {
            var rol = new Rol
            {
                nombre = model.nombre
            };

            _context.Rol.Add(rol);
            await _context.SaveChangesAsync();
            return rol;
        }
        public async Task<Rol?> EditarRol(Rol model)
        {

            _context.Rol.Update(model);
            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<Boolean> EliminarRol(int id)
        {
            var rolExistente = await _context.Rol.FindAsync(id);
            if (rolExistente == null)
            {
                return false;
            }

            _context.Rol.Remove(rolExistente);
            try
            {
            await _context.SaveChangesAsync();
            return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                 "Error al eliminar el Rol con ID {Id}", id);
                return false;
            }
        }
        public async Task<Boolean> existeNombre(string nombre)
        {
            return await _context.Rol.AnyAsync(r => r.nombre == nombre);
        }

    }
}
              