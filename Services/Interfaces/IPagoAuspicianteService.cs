using InffoEventos.Models;
public interface IPagoAuspicianteService
{
     Task<ResultadoOperacion> CrearPagoAuspiciante(PagoAuspiciante model);
    Task<ResultadoOperacion<int>> ObtenerCapacidadAuspiciantes(int idEvento);
    Task<ResultadoOperacion<List<PagoAuspiciante>>> ObtenerTodosPagosAuspiciantes();
    Task<ResultadoOperacion<PagoAuspiciante>> ObtenerPagoAuspiciantePorId(int idPago);
    Task<ResultadoOperacion<PagoAuspiciante>> ModificarPagoAuspiciante(int idPago);


}