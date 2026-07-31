using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Enums;

namespace InffoEventos.Repositories
{
    public class PagoAuspicianteRepository : IPagoAuspicianteRepository
    {
        private readonly AppDbContext _context;

        public PagoAuspicianteRepository(AppDbContext context)
        {
            _context = context;
        }
         public async Task<PagoAuspiciante?> CrearPagoAuspiciante(PagoAuspiciante model)
        {

            _context.PagoAuspiciante.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }
        public async Task<int> ObtenerCapacidadAuspiciantesAsync(int idEvento)
        {
            return await _context.PagoAuspiciante
                .Where(p => p.idEvento == idEvento &&
                            p.estadoPago == EstadoPago.Aprobado)
                .Select(p => p.TipoPagoAuspiciante!.CantidadAuspiciantes)
                .SumAsync();
        }
    }
}