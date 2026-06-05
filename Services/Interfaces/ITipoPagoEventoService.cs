using InffoEventos.Models;
public interface ITipoPagoEventoService
{
    // TipoPagoEvento
   // Task<List<TipoPagoEvento>?> ObtenerTipoPagoEventos();
    Task<ResultadoOperacion<TipoPagoEvento?>> ObtenerTipoPagoEventoPorId(int id);
    Task<ResultadoOperacion> CrearTipoPagoEvento(TipoPagoEvento model);
    Task<ResultadoOperacion> EditarTipoPagoEvento(TipoPagoEvento model);
    Task<ResultadoOperacion> EliminarTipoPagoEvento(int id);
   // Task<Boolean> existeCantidadMeses(int cantidadMeses);


}