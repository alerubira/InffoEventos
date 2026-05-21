using InffoEventos.Models;
using InffoEventos.Repositories.Interfaces;
using InffoEventos.Services.Interfaces;
using InffoEventos.Constants;

namespace InffoEventos.Services
{
    public class EmailVerificationService : IEmailVerificationService
    {
        private readonly IEmailVerificationRepository _repo;
        private readonly IEmailService _emailService;

        public EmailVerificationService(
            IEmailVerificationRepository repo,
            IEmailService emailService)
        {
            _repo = repo;
            _emailService = emailService;
        }

        // -----------------------
        // GENERAR CÓDIGO
        // -----------------------

        public async Task<ResultadoOperacion> GenerarCodigo(string email)
        {
            var codigo = new Random().Next(100000, 999999).ToString();

            var entity = new EmailVerificationCode
            {
                Email = email,
                Codigo = codigo,
                Expiracion = DateTime.UtcNow.AddMinutes(10),
                Usado = false,
                FechaCreacion = DateTime.UtcNow
            };

            await _repo.GuardarCodigo(entity);

            string cuerpo = $@"
                <h2>Verificación de email</h2>
                <p>Tu código de verificación es:</p>
                <h1>{codigo}</h1>
                <p>Este código expira en 10 minutos.</p>
            ";

            await _emailService.EnviarEmailAsync(
                email,
                "Código de verificación",
                cuerpo
            );

            return ResultadoOperacion.Ok("Código enviado correctamente");
        }

        // -----------------------
        // VALIDAR CÓDIGO
        // -----------------------

        public async Task<ResultadoOperacion> ValidarCodigo(string email, string codigo)
        {
            var registro = await _repo.ObtenerCodigo(email, codigo);

            if (registro == null)
                return ResultadoOperacion.Fail(MensajesSistema.CodigoInvalido);

            if (registro.Usado)
                return ResultadoOperacion.Fail(MensajesSistema.CodigoInvalido);

            if (registro.Expiracion < DateTime.UtcNow)
                return ResultadoOperacion.Fail(MensajesSistema.CodigoInvalido);

            registro.Usado = true;

            await _repo.GuardarCambios();

            return ResultadoOperacion.Ok("Código validado correctamente");
        }

        // -----------------------
        // REENVIAR CÓDIGO
        // -----------------------

        public async Task<ResultadoOperacion> ReenviarCodigo(string email)
        {
            var nuevoCodigo = new Random().Next(100000, 999999).ToString();

            var entity = new EmailVerificationCode
            {
                Email = email,
                Codigo = nuevoCodigo,
                Expiracion = DateTime.UtcNow.AddMinutes(10),
                Usado = false,
                FechaCreacion = DateTime.UtcNow
            };

            await _repo.GuardarCodigo(entity);

            string cuerpo = $@"
                <h2>Nuevo código de verificación</h2>
                <p>Tu nuevo código es:</p>
                <h1>{nuevoCodigo}</h1>
                <p>Este código expira en 10 minutos.</p>
            ";

            await _emailService.EnviarEmailAsync(
                email,
                "Reenvío de código de verificación",
                cuerpo
            );

            return ResultadoOperacion.Ok("Código reenviado correctamente");
        }
    }
}