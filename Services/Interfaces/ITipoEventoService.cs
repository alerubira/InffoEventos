using InffoEventos.Models;
public interface ITipoEventoService
{
    // Tipo de Evento
    Task<ResultadoOperacion<List<TipoEvento>?>> ObtenerTiposEvento();
    Task<ResultadoOperacion<TipoEvento?>> ObtenerTipoEventoPorId(int id);
    Task<ResultadoOperacion> CrearTipoEvento(TipoEvento model);
    Task<ResultadoOperacion> EditarTipoEvento(TipoEvento model);
    Task<ResultadoOperacion> EliminarTipoEvento(int id);
   // Task<Boolean> existeNombre(string nombre);


}