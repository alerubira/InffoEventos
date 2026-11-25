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
            <!DOCTYPE html>
            <html lang='es'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            </head>
            <body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Arial, Helvetica, sans-serif;'>

                <table width='100%' cellpadding='0' cellspacing='0' 
                    style='background-color:#f4f6f9; padding:40px 15px;'>
                    <tr>
                        <td align='center'>

                            <table width='100%' cellpadding='0' cellspacing='0'
                                style='max-width:500px; background-color:#ffffff;
                                        border-radius:12px; overflow:hidden;'>

                                <!-- Encabezado -->
                                <tr>
                                    <td align='center'
                                        style='background-color:#2563eb; padding:28px 20px;'>
                                        <h1 style='margin:0; color:#ffffff; font-size:26px;'>
                                            InffoEventos
                                        </h1>
                                        <p style='margin:8px 0 0; color:#dbeafe; font-size:14px;'>
                                            Toda la información de los eventos, en un solo lugar.
                                        </p>
                                    </td>
                                </tr>

                                <!-- Contenido -->
                                <tr>
                                    <td style='padding:35px 30px; text-align:center;'>

                                        <h2 style='margin:0 0 15px; color:#1e293b; font-size:22px;'>
                                            Verificación de email
                                        </h2>

                                        <p style='color:#64748b; font-size:15px; line-height:1.6;'>
                                            ¡Hola! Para continuar con tu registro,
                                            ingresá el siguiente código de verificación:
                                        </p>

                                        <!-- Código -->
                                        <div style='margin:30px 0; padding:20px;
                                                    background-color:#eff6ff;
                                                    border:1px dashed #2563eb;
                                                    border-radius:10px;'>

                                            <h1 style='margin:0; color:#2563eb;
                                                    font-size:36px; letter-spacing:8px;'>
                                                {codigo}
                                            </h1>

                                        </div>

                                        <p style='color:#64748b; font-size:14px; line-height:1.6;'>
                                            Este código tiene una validez de <strong>10 minutos</strong>.
                                        </p>

                                        <p style='color:#64748b; font-size:13px; line-height:1.6;'>
                                            Si no solicitaste esta verificación, podés ignorar
                                            este mensaje.
                                        </p>

                                    </td>
                                </tr>

                                <!-- Pie -->
                                <tr>
                                    <td align='center'
                                        style='background-color:#f8fafc; padding:20px;
                                            border-top:1px solid #e2e8f0;'>

                                        <p style='margin:0; color:#94a3b8; font-size:12px;'>
                                            © {DateTime.Now.Year} InffoEventos.
                                            Todos los derechos reservados.
                                        </p>

                                        <p style='margin:8px 0 0; color:#94a3b8; font-size:12px;'>
                                            Este es un mensaje automático. Por favor, no respondas.
                                        </p>

                                    </td>
                                </tr>

                            </table>

                        </td>
                    </tr>
                </table>

            </body>
            </html>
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
            <!DOCTYPE html>
            <html lang='es'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            </head>
            <body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Arial, Helvetica, sans-serif;'>

                <table width='100%' cellpadding='0' cellspacing='0' 
                    style='background-color:#f4f6f9; padding:40px 15px;'>
                    <tr>
                        <td align='center'>

                            <table width='100%' cellpadding='0' cellspacing='0'
                                style='max-width:500px; background-color:#ffffff;
                                        border-radius:12px; overflow:hidden;'>

                                <!-- Encabezado -->
                                <tr>
                                    <td align='center'
                                        style='background-color:#2563eb; padding:28px 20px;'>
                                        <h1 style='margin:0; color:#ffffff; font-size:26px;'>
                                            InffoEventos
                                        </h1>
                                        <p style='margin:8px 0 0; color:#dbeafe; font-size:14px;'>
                                            Toda la información de los eventos, en un solo lugar.
                                        </p>
                                    </td>
                                </tr>

                                <!-- Contenido -->
                                <tr>
                                    <td style='padding:35px 30px; text-align:center;'>

                                        <h2 style='margin:0 0 15px; color:#1e293b; font-size:22px;'>
                                            Verificación de email
                                        </h2>

                                        <p style='color:#64748b; font-size:15px; line-height:1.6;'>
                                            ¡Hola! Para continuar con tu registro,
                                            ingresá nuevo código de verificación:
                                        </p>

                                        <!-- Código -->
                                        <div style='margin:30px 0; padding:20px;
                                                    background-color:#eff6ff;
                                                    border:1px dashed #2563eb;
                                                    border-radius:10px;'>

                                            <h1 style='margin:0; color:#2563eb;
                                                    font-size:36px; letter-spacing:8px;'>
                                                {nuevoCodigo}
                                            </h1>

                                        </div>

                                        <p style='color:#64748b; font-size:14px; line-height:1.6;'>
                                            Este código tiene una validez de <strong>10 minutos</strong>.
                                        </p>

                                        <p style='color:#64748b; font-size:13px; line-height:1.6;'>
                                            Si no solicitaste esta verificación, podés ignorar
                                            este mensaje.
                                        </p>

                                    </td>
                                </tr>

                                <!-- Pie -->
                                <tr>
                                    <td align='center'
                                        style='background-color:#f8fafc; padding:20px;
                                            border-top:1px solid #e2e8f0;'>

                                        <p style='margin:0; color:#94a3b8; font-size:12px;'>
                                            © {DateTime.Now.Year} InffoEventos.
                                            Todos los derechos reservados.
                                        </p>

                                        <p style='margin:8px 0 0; color:#94a3b8; font-size:12px;'>
                                            Este es un mensaje automático. Por favor, no respondas.
                                        </p>

                                    </td>
                                </tr>

                            </table>

                        </td>
                    </tr>
                </table>

            </body>
            </html>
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