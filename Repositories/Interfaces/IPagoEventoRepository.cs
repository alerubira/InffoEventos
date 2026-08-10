using InffoEventos.Models;
public interface IPagoEventoRepository
{
    Task<PagoEvento?> CrearPagoEvento(PagoEvento model);
    Task<List<PagoEvento>> ObtenerTodosPagosEventos();
    Task<PagoEvento?> ObtenerPagoEventoPorId(int idPago);
    Task<bool> ActualizarPagoEvento(PagoEvento model);

}