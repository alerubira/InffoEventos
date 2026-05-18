using System.Security.Claims;
using InffoEventos.ViewModels;
using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface IAuthService
    {
        Task Registrar(RegisterVM model);

        Task<Usuario?> IniciarSesion(LoginVM model);

        Task<List<Claim>> GenerarClaims(Usuario usuario);

        Task CerrarSesion(HttpContext httpContext);

        Task SolicitarRecuperacionContrasena(string email, string scheme);

        Task CambiarContrasena(string token, string nuevaContrasena);

        Task<bool> ValidarToken(string token);
    }
}