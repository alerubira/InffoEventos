using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Enums;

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
            return await ObtenerConsultaBase()
                .ToListAsync();
        }
        public async Task<List<PagoEvento>> ObtenerRequiereFacturacion()
        {
            return await ObtenerConsultaBase()
                .Where(p => p.factura)
                .ToListAsync();
        }
        public async Task<List<PagoEvento>> ObtenerNoRequiereFacturacion()
        {
            return await ObtenerConsultaBase()
                .Where(p => !p.factura)
                .ToListAsync();
        }
        public async Task<List<PagoEvento>> ObtenerFacturaEntregada()
        {
            return await ObtenerConsultaBase()
                .Where(p => p.facturaEntregada)
                .ToListAsync();
        }
        public async Task<List<PagoEvento>> ObtenerFacturaNoEntregada()
        {
            return await ObtenerConsultaBase()
                .Where(p => p.factura && !p.facturaEntregada)
                .ToListAsync();
        }
        public async Task<List<PagoEvento>> ObtenerPorEstadoFactura(EstadoPago estado)
        {
            return await ObtenerConsultaBase()
                .Where(p => p.estadoPago == estado)
                .ToListAsync();
        }
        private IQueryable<PagoEvento> ObtenerConsultaBase()
        {
            return _context.PagoEvento
                .Include(p => p.TipoPagoEvento)
                .Include(p => p.Evento)
                .Include(p => p.Promocion);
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