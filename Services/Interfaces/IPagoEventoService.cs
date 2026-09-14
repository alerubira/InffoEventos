using InffoEventos.Models;
using InffoEventos.Enums;
public interface IPagoEventoService
{
    
   
    Task<ResultadoOperacion> CrearPagoEvento(PagoEvento model);
   Task<ResultadoOperacion<List<PagoEvento>>> ObtenerTodosPagosEvento(bool? factura, 
   bool? facturaEntregada , EstadoPago? estado);
    Task<ResultadoOperacion<PagoEvento>> ObtenerPagoEventoPorId(int idPago);
    Task<ResultadoOperacion<PagoEvento>> ModificarPagoEvento(int idPago);

}