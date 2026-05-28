using InffoEventos.Models;
public interface IRolService
{
    // Rol
   // Task<List<Rol>?> ObtenerRoles();
    Task<ResultadoOperacion<Rol?>> ObtenerRolPorId(int id);
    Task<ResultadoOperacion> CrearRol(Rol model);
    Task<ResultadoOperacion> EditarRol(Rol model);
    Task<ResultadoOperacion> EliminarRol(int id);
   // Task<Boolean> existeNombre(string nombre);


}