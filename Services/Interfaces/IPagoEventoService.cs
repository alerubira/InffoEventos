using InffoEventos.Models;
public interface IPagoEventoService
{
    
   // Task<List<Rol>?> ObtenerRoles();
   // Task<ResultadoOperacion<Rol?>> ObtenerRolPorId(int id);
    Task<ResultadoOperacion> CrearPagoEvento(PagoEvento model);
   // Task<ResultadoOperacion> EditarRol(Rol model);
   // Task<ResultadoOperacion> EliminarRol(int id);
   // Task<Boolean> existeNombre(string nombre);


}