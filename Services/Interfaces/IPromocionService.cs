using InffoEventos.Models;
public interface IPromocionService
{
    // Promocion
      Task<ResultadoOperacion> CrearPromocion(Promocion model);
      Task<ResultadoOperacion<Promocion?>> ObtenerPromocionPorId(int id);
       Task<ResultadoOperacion<Promocion>> ObtenerPromocionValida(string codigo);
       Task<ResultadoOperacion> EditarPromocion(Promocion model);
       Task<ResultadoOperacion> EliminarPromocion(int id);
       Task<ResultadoOperacion<List<Promocion>>> ObtenerPromociones();
       Task<ResultadoOperacion<ResultadoPromocionDTO>> ObtenerPromocionAplicada(BuscarPromocionDTO dto);
    /*
  
   
    */
   // Task<Boolean> existeNombre(string nombre);


}