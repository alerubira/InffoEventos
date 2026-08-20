using InffoEventos.Models;
using InffoEventos.ViewModels;
public interface IDenunciaService
{
    // Denuncia
    Task<ResultadoOperacion<List<Denuncia>>> ObtenerDenuncias();
    Task<ResultadoOperacion<Denuncia?>> ObtenerDenunciaPorId(int id);
    Task<ResultadoOperacion> CrearDenuncia(CrearDenunciaVM ViewModel);
    Task<ResultadoOperacion> EditarDenuncia(int idDenuncia);
   


}