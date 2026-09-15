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
         public async Task<List<PagoAuspiciante>> ObtenerTodosPagosAuspiciante()
        {
            return await ObtenerConsultaBase()
                .ToListAsync();
        }
        public async Task<List<PagoAuspiciante>> ObtenerRequiereFacturacion()
        {
            return await ObtenerConsultaBase()
                .Where(p => p.factura)
                .ToListAsync();
        }
        public async Task<List<PagoAuspiciante>> ObtenerNoRequiereFacturacion()
        {
            return await ObtenerConsultaBase()
                .Where(p => !p.factura)
                .ToListAsync();
        }
        public async Task<List<PagoAuspiciante>> ObtenerFacturaEntregada()
        {
            return await ObtenerConsultaBase()
                .Where(p => p.facturaEntregada)
                .ToListAsync();
        }
        public async Task<List<PagoAuspiciante>> ObtenerFacturaNoEntregada()
        {
            return await ObtenerConsultaBase()
                .Where(p => p.factura && !p.facturaEntregada)
                .ToListAsync();
        }
        public async Task<List<PagoAuspiciante>> ObtenerPorEstadoFactura(EstadoPago estado)
        {
            return await ObtenerConsultaBase()
                .Where(p => p.estadoPago == estado)
                .ToListAsync();
        }
        private IQueryable<PagoAuspiciante> ObtenerConsultaBase()
        {
            return _context.PagoAuspiciante
                .Include(p => p.TipoPagoAuspiciante)
                .Include(p => p.Evento)
                .Include(p => p.Promocion);
        }

        public async Task<PagoAuspiciante?> ObtenerPagoAuspiciantePorId(int idPago)
        {
            return await _context.PagoAuspiciante
            .Include(p => p.Evento)
                .ThenInclude(e => e!.Usuario)
            .Include(p => p.TipoPagoAuspiciante)
            .Include(p => p.Promocion)
            .Include(p => p.DatosFacturacion)
            .FirstOrDefaultAsync(p => p.idPagoAuspiciante == idPago);
        }
        public async Task<bool> ActualizarPagoAuspiciante(PagoAuspiciante model)
        {
            _context.PagoAuspiciante.Attach(model);

            _context.Entry(model)
                .Property(p => p.facturaEntregada)
                .IsModified = true;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}