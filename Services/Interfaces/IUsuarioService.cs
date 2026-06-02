using InffoEventos.Models;
using InffoEventos.ViewModels;
public interface IUsuarioService
{
 
  Task<ResultadoOperacion<UsuarioDetalleVM?>> ObtenerUsuarioPorId(int id);
   Task<ResultadoOperacion<UsuarioEditarVM?>> ObtenerUsuarioPorIdEdit(int id);
   Task<ResultadoOperacion> EditarUsuario(UsuarioEditarVM model,int id);
    Task<ResultadoOperacion> EditarPassword(UsuarioEditarPasswordVM model,int id);
    Task<ResultadoOperacion> ActualizarLogo(
    IFormFile logo,
    int idUsuario,int idClaim);
}