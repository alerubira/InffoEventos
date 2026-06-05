using InffoEventos.Models;
public interface ITipoPagoEventoRepository
{
    // Tipo de Pago para Evento
    Task<List<TipoPagoEvento>?> ObtenerTiposPagoEvento();
    Task<TipoPagoEvento?> ObtenerTipoPagoEventoPorId(int id);
    Task<TipoPagoEvento?> CrearTipoPagoEvento(TipoPagoEvento model);
    Task<TipoPagoEvento?> EditarTipoPagoEvento(TipoPagoEvento model);
    Task<Boolean> EliminarTipoPagoEvento(int id);
    Task<Boolean> existeCantidadMeses(int cantidadMeses);


}