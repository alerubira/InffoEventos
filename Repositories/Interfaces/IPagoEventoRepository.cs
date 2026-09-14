using InffoEventos.Models;
using InffoEventos.Enums;
public interface IPagoEventoRepository
{
    Task<PagoEvento?> CrearPagoEvento(PagoEvento model);
    Task<List<PagoEvento>> ObtenerTodosPagosEventos();
    Task<List<PagoEvento>> ObtenerRequiereFacturacion();
    Task<List<PagoEvento>> ObtenerNoRequiereFacturacion();
    Task<List<PagoEvento>> ObtenerFacturaEntregada();
    Task<List<PagoEvento>> ObtenerFacturaNoEntregada();
     Task<List<PagoEvento>> ObtenerPorEstadoFactura(EstadoPago estado);

    Task<PagoEvento?> ObtenerPagoEventoPorId(int idPago);
    Task<bool> ActualizarPagoEvento(PagoEvento model);

}