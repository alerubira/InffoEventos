using InffoEventos.Models;
using InffoEventos.ViewModels;
public interface IUsuarioService
{
    // Usuario
   // Task<List<Usuario>?> ObtenerUsuarios();
  /*  
    Task<ResultadoOperacion> CrearUsuario(Usuario model);
    
    Task<ResultadoOperacion> EliminarUsuario(int id);
   // Task<Boolean> existeNombre(string nombre);
*/
  Task<ResultadoOperacion<UsuarioDetalleVM?>> ObtenerUsuarioPorId(int id);
   Task<ResultadoOperacion<UsuarioEditarVM?>> ObtenerUsuarioPorIdEdit(int id);
   Task<ResultadoOperacion> EditarUsuario(UsuarioEditarVM model,int id);
    Task<ResultadoOperacion> EditarPassword(UsuarioEditarPasswordVM model,int id);
}