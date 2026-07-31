using InffoEventos.Models;
public interface IPagoAuspicianteRepository
{
   // Task<List<Rol>?> ObtenerRoles();
    //Task<Rol?> ObtenerRolPorId(int id);
    Task<PagoAuspiciante?> CrearPagoAuspiciante(PagoAuspiciante model);
    Task<int> ObtenerCapacidadAuspiciantesAsync(int idEvento);
   // Task<Rol?> EditarRol(Rol model);
   //  Task<Boolean> EliminarRol(int id);
   // Task<Boolean> existeNombre(string nombre);


}