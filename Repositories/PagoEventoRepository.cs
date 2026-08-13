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
       public async Task<List<PagoEvento>> ObtenerTodosPagosEventos()
        {
            return await _context.PagoEvento
                .Include(p => p.Evento)
                .Include(p => p.TipoPagoEvento)
                .Include(p => p.Promocion)
                .ToListAsync();
        }
        public async Task<PagoEvento?> ObtenerPagoEventoPorId(int idPago)
        {
            return await _context.PagoEvento
            .Include(p => p.Evento)
                .ThenInclude(e => e!.Usuario)
            .Include(p => p.TipoPagoEvento)
            .Include(p => p.Promocion)
            .Include(p => p.DatosFacturacion)
            .FirstOrDefaultAsync(p => p.idPago == idPago);
        }
        public async Task<bool> ActualizarPagoEvento(PagoEvento model)
        {
            _context.PagoEvento.Attach(model);

            _context.Entry(model)
                .Property(p => p.facturaEntregada)
                .IsModified = true;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}