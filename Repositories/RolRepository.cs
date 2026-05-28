using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class RolRepository : IRolRepository
    {
        private readonly AppDbContext _context;

        public RolRepository(AppDbContext context)
        {
            _context = context;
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
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Boolean> existeNombre(string nombre)
        {
            return await _context.Rol.AnyAsync(r => r.nombre == nombre);
        }

    }
}
              