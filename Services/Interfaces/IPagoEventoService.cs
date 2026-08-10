using InffoEventos.Models;
public interface IPagoEventoService
{
    
   
    Task<ResultadoOperacion> CrearPagoEvento(PagoEvento model);
   Task<ResultadoOperacion<List<PagoEvento>>> ObtenerTodosPagosEvento();
    Task<ResultadoOperacion<PagoEvento>> ObtenerPagoEventoPorId(int idPago);
    Task<ResultadoOperacion<PagoEvento>> ModificarPagoEvento(int idPago);

}