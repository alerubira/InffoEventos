using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using InffoEventos.Data;
using InffoEventos.Models;
using InffoEventos.Security;
using InffoEventos.ViewModels;
using InffoEventos.Repositories;
using InffoEventos.Services.Interfaces;
using InffoEventos.Constants;

namespace InffoEventos.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepositorioAuth _repo;
        private readonly PasswordService _passwordService;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            IRepositorioAuth repo,
            PasswordService passwordService,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor)
        {
            _repo = repo;
            _passwordService = passwordService;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
        }

        // -----------------------
        // REGISTER
        // -----------------------

        public async Task<ResultadoOperacion> Registrar(RegisterVM model)
        {
            bool existe = await _repo.ExisteEmail(model.Email);

            if (existe)
                return ResultadoOperacion.Fail(
                    MensajesSistema.EmailYaRegistrado
                );

            string hash = _passwordService.HashPassword(model.Password);

            Usuario usuario = new Usuario
            {
                nombre = model.Nombre,
                apellido = model.Apellido,
                email = model.Email,
                claveHash = hash,
                telefono = model.Telefono,
                nombreOrganizacion = model.NombreOrganizacion,
                idRol = RolesSistema.Organizador,
                fechaRegistro = DateTime.UtcNow,
                activo=true
            };

            await _repo.AgregarUsuario(usuario);
            await _repo.GuardarCambios();

            return ResultadoOperacion.Ok(
                MensajesSistema.EXITO
            );
        }

        // -----------------------
        // LOGIN
        // -----------------------

        public async Task<ResultadoOperacion<Usuario>> IniciarSesion(LoginVM model)
        {
            var usuario = await _repo.ObtenerUsuarioPorEmail(model.Email);

            if (usuario == null)
                return ResultadoOperacion<Usuario>.Fail(
                    MensajesSistema.UsuarioClaveIncorrecta
                );

            bool valido = _passwordService.VerifyPassword(
                model.Password,
                usuario.claveHash
            );

            if (!valido)
                return ResultadoOperacion<Usuario>.Fail(
                    MensajesSistema.UsuarioClaveIncorrecta
                );

            return ResultadoOperacion<Usuario>.Ok(usuario);
        }

        // -----------------------
        // CLAIMS
        // -----------------------

        public Task<ResultadoOperacion<List<Claim>>> GenerarClaims(Usuario usuario)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.idUsuario.ToString()),
                new Claim(ClaimTypes.Name, $"{usuario.nombre} {usuario.apellido}"),
                new Claim(ClaimTypes.Email, usuario.email),
                new Claim(ClaimTypes.Role, usuario.idRol.ToString())
            };

            return Task.FromResult(
                ResultadoOperacion<List<Claim>>.Ok(claims)
            );
        }

        // -----------------------
        // LOGOUT
        // -----------------------

        public async Task<ResultadoOperacion> CerrarSesion(HttpContext httpContext)
        {
            await httpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return ResultadoOperacion.Ok();
        }

        // -----------------------
        // FORGOT PASSWORD
        // -----------------------

        public async Task<ResultadoOperacion> SolicitarRecuperacionContrasena(string email, string scheme)
        {
            var usuario = await _repo.ObtenerUsuarioPorEmail(email);

            if (usuario == null)
                return ResultadoOperacion.Ok(); // respuesta genérica por seguridad

            string token = Guid.NewGuid().ToString();

            var resetToken = new PasswordResetToken
            {
                UsuarioId = usuario.idUsuario,
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(30),
                Usado = false
            };

            await _repo.AgregarTokenRecuperacion(resetToken);
            await _repo.GuardarCambios();

            var request = _httpContextAccessor.HttpContext!.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            var resetLink = $"{baseUrl}/Auth/ResetPassword?token={token}";

            string cuerpo = $@"
                <h2>Recuperación de contraseña</h2>
                <p>Haz clic en el enlace:</p>
                <a href='{resetLink}'>Restablecer contraseña</a>
                <p>Expira en 30 minutos</p>
            ";

            await _emailService.EnviarEmailAsync(
                usuario.email,
                "Recuperación de contraseña",
                cuerpo
            );

            return ResultadoOperacion.Ok();
        }

        // -----------------------
        // VALIDAR TOKEN
        // -----------------------

        public async Task<ResultadoOperacion<bool>> ValidarToken(string token)
        {
            var reset = await _repo.ObtenerTokenValido(token);

            return ResultadoOperacion<bool>.Ok(reset != null);
        }

        // -----------------------
        // RESET PASSWORD
        // -----------------------

        public async Task<ResultadoOperacion> CambiarContrasena(string token, string nuevaContrasena)
        {
            var reset = await _repo.ObtenerTokenValido(token);

            if (reset == null)
                return ResultadoOperacion.Fail(
                    Constants.MensajesSistema.TokenInvalido
                );

            string hash = _passwordService.HashPassword(nuevaContrasena);

            reset.Usuario.claveHash = hash;

            await _repo.MarcarTokenComoUsado(reset);
            await _repo.GuardarCambios();

            return ResultadoOperacion.Ok(
                Constants.MensajesSistema.EXITO
            );
        }
       public async Task<ResultadoOperacion> ValidarEmailDisponible(string email)
        {
            bool existe = await _repo.ExisteEmail(email);

            if (existe)
                return ResultadoOperacion.Fail(
                    MensajesSistema.EmailYaRegistrado
                );

            return ResultadoOperacion.Ok("Email disponible");
        }
    }
}