using InffoEventos.Models;
using InffoEventos.ViewModels;
public interface IUsuarioService
{
 
  Task<ResultadoOperacion<UsuarioDetalleVM?>> ObtenerUsuarioDetalleVM();
   Task<ResultadoOperacion<UsuarioEditarVM?>> ObtenerUsuarioEditVM();
   Task<ResultadoOperacion> EditarUsuario(UsuarioEditarVM model);
    Task<ResultadoOperacion> EditarPassword(UsuarioEditarPasswordVM model);
    Task<ResultadoOperacion> ActualizarLogo(
    IFormFile logo,
    int idUsuario);
     Task<ResultadoOperacion> ActualizarBanner(
    IFormFile banner,
    int idUsuario);
}