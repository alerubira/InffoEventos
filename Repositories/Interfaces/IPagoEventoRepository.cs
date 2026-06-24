using InffoEventos.Models;
public interface IPagoEventoRepository
{
   // Task<List<Rol>?> ObtenerRoles();
    //Task<Rol?> ObtenerRolPorId(int id);
    Task<PagoEvento?> CrearPagoEvento(PagoEvento model);
   // Task<Rol?> EditarRol(Rol model);
   //  Task<Boolean> EliminarRol(int id);
   // Task<Boolean> existeNombre(string nombre);


}