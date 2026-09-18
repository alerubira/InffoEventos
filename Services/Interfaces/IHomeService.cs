using InffoEventos.Models;
using InffoEventos.ViewModels;
public interface IHomeService
{
    Task<ResultadoOperacion<HomeIndexVM>> ObtenerEventosPublicadosAsync(
        
        int? idTipoEvento,
        string? provincia,
        string? localidad );
}