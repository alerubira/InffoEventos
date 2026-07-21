using Microsoft.EntityFrameworkCore;
using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;

namespace InffoEventos.Repositories
{
    public class UbicacionRepository : IUbicacionRepository
    {
        private readonly AppDbContext _context;

        public UbicacionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Ubicacion?> BuscarAsync(
            string nombreLugar,
            string direccion,
            string ciudad,
            string provincia,
            string pais)
        {
            return await _context.Ubicacion
                .FirstOrDefaultAsync(u =>
                    u.nombreLugar == nombreLugar &&
                    u.direccion == direccion &&
                    u.ciudad == ciudad &&
                    u.provincia == provincia &&
                    u.pais == pais);
        }

        public async Task CrearAsync(Ubicacion ubicacion)
        {
            await _context.Ubicacion.AddAsync(ubicacion);
        }
        public async Task<Ubicacion?> ObtenerPorIdAsync(int idUbicacion)
        {
            return await _context.Ubicacion
                .FirstOrDefaultAsync(u => u.idUbicacion == idUbicacion);
        }

        public Task ActualizarAsync(Ubicacion ubicacion)
        {
            _context.Ubicacion.Update(ubicacion);
            return Task.CompletedTask;
        }
    }
}