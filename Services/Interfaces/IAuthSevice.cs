using System.Security.Claims;
using InffoEventos.ViewModels;
using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ResultadoOperacion> Registrar(RegisterVM model);

        Task<ResultadoOperacion<Usuario>> IniciarSesion(LoginVM model);

        Task<ResultadoOperacion<List<Claim>>> GenerarClaims(Usuario usuario);

        Task<ResultadoOperacion> CerrarSesion(HttpContext httpContext);

        Task<ResultadoOperacion> SolicitarRecuperacionContrasena(string email, string scheme);

        Task<ResultadoOperacion> CambiarContrasena(string token, string nuevaContrasena);

        Task<ResultadoOperacion<bool>> ValidarToken(string token);
        Task<ResultadoOperacion> ValidarEmailDisponible(string email);
    }
}