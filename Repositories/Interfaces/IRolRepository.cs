using InffoEventos.Models;
public interface IRolRepository
{
    // Rol
    Task<List<Rol>?> ObtenerRoles();
    Task<Rol?> ObtenerRolPorId(int id);
    Task<Rol?> CrearRol(Rol model);
    Task<Rol?> EditarRol(Rol model);
     Task<Boolean> EliminarRol(int id);
    Task<Boolean> existeNombre(string nombre);


}