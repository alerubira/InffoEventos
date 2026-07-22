using InffoEventos.Models;
public interface ITipoPagoAuspicianteService
{
    // TipoPagoAuspiciante
    Task<ResultadoOperacion<List<TipoPagoAuspiciante>>> ObtenerTiposPagoAuspiciante();
    Task<ResultadoOperacion<TipoPagoAuspiciante?>> ObtenerTipoPagoAuspiciantePorId(int id);
    Task<ResultadoOperacion> CrearTipoPagoAuspiciante(TipoPagoAuspiciante model);
    Task<ResultadoOperacion> EditarTipoPagoAuspiciante(TipoPagoAuspiciante model);
    Task<ResultadoOperacion> EliminarTipoPagoAuspiciante(int id);
   // Task<Boolean> existeCantidadAuspiciantes(int cantidadAuspiciantes);


}