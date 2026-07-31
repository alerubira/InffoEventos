using InffoEventos.Models;
public interface IAuspicianteService
{
    // Auspiciante
      Task<ResultadoOperacion> CrearAuspiciante(Auspiciante model, IFormFile? bannerAuspiciante);
      Task<ResultadoOperacion> EditarAuspiciante(Auspiciante model, IFormFile? bannerAuspiciante);
     Task<ResultadoOperacion<Auspiciante?>> ObtenerAuspiciantePorId(int idAuspiciante);
     // Task<ResultadoOperacion> EditarAuspiciante(Auspiciante model);
       Task<ResultadoOperacion> EliminarAuspiciante(int Auspiciante);
       Task<ResultadoOperacion<List<Auspiciante>>> ObtenerAuspiciantesPorEvento(int idEvento);
       Task<ResultadoOperacion<int>> ObtenerCantidadAuspiciantesPorEvento(int idEvento);
    /*
  
   
    */
   // Task<Boolean> existeNombre(string nombre);


}