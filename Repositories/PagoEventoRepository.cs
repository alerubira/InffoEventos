using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InffoEventos.Repositories
{
    public class PagoEventoRepository : IPagoEventoRepository
    {
        private readonly AppDbContext _context;

        public PagoEventoRepository(AppDbContext context)
        {
            _context = context;
        }
         public async Task<PagoEvento?> CrearPagoEvento(PagoEvento model)
        {

            _context.PagoEvento.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }
    }
}