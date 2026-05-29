using InffoEventos.Models;
public interface IUsuarioRepository
{
    // Usuario
  /*  Task<List<Usuario>?> ObtenerUsuarios();
   
    Task<Usuario?> CrearUsuario(Usuario model);
    
    Task<Boolean> EliminarUsuario(int id);
    Task<Boolean> existeEmail(string email);
*/
   Task<Usuario?> ObtenerUsuarioPorId(int id);
   Task GuardarCambios();
}