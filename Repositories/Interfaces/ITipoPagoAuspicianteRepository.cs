using InffoEventos.Models;
public interface ITipoPagoAuspicianteRepository
{
    // Tipo de Pago para Auspiciante
    Task<List<TipoPagoAuspiciante>> ObtenerTiposPagoAuspiciante();
    Task<TipoPagoAuspiciante?> ObtenerTipoPagoAuspiciantePorId(int id);
    Task<TipoPagoAuspiciante?> CrearTipoPagoAuspiciante(TipoPagoAuspiciante model);
    Task<TipoPagoAuspiciante?> EditarTipoPagoAuspiciante(TipoPagoAuspiciante model);
    Task<Boolean> EliminarTipoPagoAuspiciante(int id);
    Task<Boolean> existeCantidadAuspiciantes(int cantidadAuspiciantes);


}