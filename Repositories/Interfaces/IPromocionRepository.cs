using InffoEventos.Models;
public interface IPromocionRepository
{
    // Promocion
    Task<List<Promocion>> ObtenerPromociones();
    Task<Promocion?> CrearPromocion(Promocion model);
     Task<Boolean> existeCodigo(string codigo);
     Task<Promocion?> ObtenerPromocionPorId(int id);
     Task<Promocion?> BuscarPorCodigoAsync(string codigo);
     Task<Promocion?> EditarPromocion(Promocion model);
     Task<Boolean> EliminarPromocion(int id);
   /* 
    
    
     
   */

}