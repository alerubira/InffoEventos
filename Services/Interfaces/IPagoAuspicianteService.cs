using InffoEventos.Models;
public interface IPagoAuspicianteService
{
    
   // Task<List<Rol>?> ObtenerRoles();
   // Task<ResultadoOperacion<Rol?>> ObtenerRolPorId(int id);
    Task<ResultadoOperacion> CrearPagoAuspiciante(PagoAuspiciante model);
    Task<ResultadoOperacion<int>> ObtenerCapacidadAuspiciantes(int idEvento);
   // Task<ResultadoOperacion> EditarRol(Rol model);
   // Task<ResultadoOperacion> EliminarRol(int id);
   // Task<Boolean> existeNombre(string nombre);


}