using InffoEventos.Models;
public interface IPagoAuspicianteRepository
{
   
    Task<PagoAuspiciante?> CrearPagoAuspiciante(PagoAuspiciante model);
    Task<int> ObtenerCapacidadAuspiciantesAsync(int idEvento);
   Task<List<PagoAuspiciante>> ObtenerTodosPagosAuspiciante();
    Task<PagoAuspiciante?> ObtenerPagoAuspiciantePorId(int idPago);
    Task<bool> ActualizarPagoAuspiciante(PagoAuspiciante model);


}