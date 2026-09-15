using InffoEventos.Models;
using InffoEventos.Enums;
public interface IPagoAuspicianteService
{
     Task<ResultadoOperacion> CrearPagoAuspiciante(PagoAuspiciante model);
    Task<ResultadoOperacion<int>> ObtenerCapacidadAuspiciantes(int idEvento);
    Task<ResultadoOperacion<List<PagoAuspiciante>>> ObtenerTodosPagosAuspiciantes(bool? factura, 
          bool? facturaEntregada , EstadoPago? estado);
    Task<ResultadoOperacion<PagoAuspiciante>> ObtenerPagoAuspiciantePorId(int idPago);
    Task<ResultadoOperacion<PagoAuspiciante>> ModificarPagoAuspiciante(int idPago);


}