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
        private readonly IAuthRepository _repo;
        private readonly PasswordService _passwordService;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            IAuthRepository repo,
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
            <!DOCTYPE html>
            <html lang='es'>
            <head>
                <meta charset='UTF-8'>
            </head>
            <body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Arial, Helvetica, sans-serif;'>

                <div style='max-width:600px; margin:40px auto; padding:20px;'>

                    <div style='background-color:#ffffff; border-radius:12px; overflow:hidden; border:1px solid #e5e7eb;'>

                        <div style='background-color:#212529; padding:25px; text-align:center;'>
                            <h1 style='color:#ffffff; margin:0; font-size:24px;'>
                                InffoEventos
                            </h1>
                        </div>

                        <div style='padding:35px 30px; text-align:center;'>

                            <h2 style='color:#212529; margin-top:0;'>
                                Recuperación de contraseña
                            </h2>

                            <p style='color:#555555; font-size:15px; line-height:1.6;'>
                                Hemos recibido una solicitud para restablecer la contraseña de tu cuenta.
                            </p>

                            <p style='color:#555555; font-size:15px; line-height:1.6;'>
                                Para continuar, hacé clic en el siguiente botón:
                            </p>

                            <div style='margin:30px 0;'>
                                <a href='{resetLink}'
                                style='display:inline-block; background-color:#0d6efd; color:#ffffff; text-decoration:none; padding:14px 30px; border-radius:6px; font-size:15px; font-weight:bold;'>
                                    Restablecer contraseña
                                </a>
                            </div>

                            <p style='color:#777777; font-size:13px; line-height:1.6;'>
                                Este enlace es válido durante <strong>30 minutos</strong>.
                            </p>

                            <p style='color:#777777; font-size:13px; line-height:1.6;'>
                                Si no solicitaste recuperar tu contraseña, podés ignorar este correo.
                                Tu cuenta permanecerá segura.
                            </p>

                        </div>

                        <div style='background-color:#f8f9fa; padding:18px; text-align:center; border-top:1px solid #eeeeee;'>
                            <p style='color:#999999; font-size:12px; margin:0;'>
                                © InffoEventos - Toda la información de los eventos, en un solo lugar.
                            </p>
                        </div>

                    </div>
                </div>

            </body>
            </html>";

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