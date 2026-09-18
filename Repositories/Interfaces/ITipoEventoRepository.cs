using InffoEventos.Models;
using InffoEventos.ViewModels;
public interface ITipoEventoRepository
{
    // Tipo de Evento
    Task<List<TipoEvento>?> ObtenerTiposEvento();
    Task<TipoEvento?> ObtenerTipoEventoPorId(int id);
    Task<TipoEvento?> CrearTipoEvento(TipoEvento model);
    Task<TipoEvento?> EditarTipoEvento(TipoEvento model);
     Task<Boolean> EliminarTipoEvento(int id);
    Task<Boolean> existeNombre(string nombre);
    Task<List<TipoEventoFiltroVM>> ObtenerTiposEventoConCantidadAsync();


}