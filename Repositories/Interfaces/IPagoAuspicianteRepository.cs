using InffoEventos.Models;
using InffoEventos.Enums;
public interface IPagoAuspicianteRepository
{
   
    Task<PagoAuspiciante?> CrearPagoAuspiciante(PagoAuspiciante model);
    Task<int> ObtenerCapacidadAuspiciantesAsync(int idEvento);
   Task<List<PagoAuspiciante>> ObtenerTodosPagosAuspiciante();
    Task<List<PagoAuspiciante>> ObtenerRequiereFacturacion();
    Task<List<PagoAuspiciante>> ObtenerNoRequiereFacturacion();
    Task<List<PagoAuspiciante>> ObtenerFacturaEntregada();
    Task<List<PagoAuspiciante>> ObtenerFacturaNoEntregada();
     Task<List<PagoAuspiciante>> ObtenerPorEstadoFactura(EstadoPago estado);

    Task<PagoAuspiciante?> ObtenerPagoAuspiciantePorId(int idPago);
    Task<bool> ActualizarPagoAuspiciante(PagoAuspiciante model);


}