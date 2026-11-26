using InffoEventos.Services.Interfaces;
using InffoEventos.Models;
using InffoEventos.Constants;

namespace InffoEventos.Services
{
    public class EnviarFacturaService : IEnviarFacturaService
    {
        private readonly IEmailService _emailService;
        private readonly IPagoEventoService _pagoEventoService;
        private readonly IPagoAuspicianteService _pagoAuspicianteService;

        public EnviarFacturaService(IEmailService emailService,
         IPagoEventoService pagoEventoService,
         IPagoAuspicianteService pagoAuspicianteService)
        {
            _emailService = emailService;
            _pagoEventoService = pagoEventoService;
            _pagoAuspicianteService = pagoAuspicianteService;
        }

        public async Task<ResultadoOperacion> EnviarFacturaPagoEventoAsync(
            int idPago,
            byte[] archivo,
            string nombreArchivo)
        {
            var pagoEvento = await _pagoEventoService.ObtenerPagoEventoPorId(idPago);

            if (!pagoEvento.Exito || pagoEvento.Datos == null)
            {
                return ResultadoOperacion.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }

            var pago = pagoEvento.Datos;

            var organizador = pago.Evento?.Usuario;

            if (organizador == null)
            {
                return ResultadoOperacion.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }

            var emailOrganizador = organizador.email;

            if (string.IsNullOrWhiteSpace(emailOrganizador))
            {
                return ResultadoOperacion.Fail(
                    "El organizador no tiene un email registrado.");
            }

            if (archivo == null || archivo.Length == 0)
            {
                return ResultadoOperacion.Fail(
                    "No se recibió el archivo de la factura.");
            }

            if (string.IsNullOrWhiteSpace(nombreArchivo))
            {
                return ResultadoOperacion.Fail(
                    "El archivo de la factura no tiene un nombre válido.");
            }

            var email = ConstruirEmailFacturaPagoEvento(pago);

            try
            {
                await _emailService.EnviarEmailConAdjuntoAsync(
                    emailOrganizador,
                    email.Asunto,
                    email.Cuerpo,
                    archivo,
                    nombreArchivo);
            }
            catch (Exception)
            {
                return ResultadoOperacion.Fail(
                    "No se pudo enviar la factura por correo electrónico.");
            }

            var resultadoModificacion =
                await _pagoEventoService.ModificarPagoEvento(idPago);

            if (!resultadoModificacion.Exito)
            {
                return ResultadoOperacion.Fail(
                    resultadoModificacion.Mensaje?? "No se pudo modificar el estado del pago.");
            }


            return ResultadoOperacion.Ok(
                "Factura enviada correctamente.");
        }
        public async Task<ResultadoOperacion> EnviarFacturaPagoAuspicianteAsync(
            int idPago,
            byte[] archivo,
            string nombreArchivo)
        {
             var pagoAuspiciante = await _pagoAuspicianteService.ObtenerPagoAuspiciantePorId(idPago);

            if (!pagoAuspiciante.Exito || pagoAuspiciante.Datos == null)
            {
                return ResultadoOperacion.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }

            var pago = pagoAuspiciante.Datos;

            var organizador = pago.Evento?.Usuario;

            if (organizador == null)
            {
                return ResultadoOperacion.Fail(
                    MensajesSistema.ObjetoNoEncontrado);
            }

            var emailOrganizador = organizador.email;

            if (string.IsNullOrWhiteSpace(emailOrganizador))
            {
                return ResultadoOperacion.Fail(
                    "El organizador no tiene un email registrado.");
            }

            if (archivo == null || archivo.Length == 0)
            {
                return ResultadoOperacion.Fail(
                    "No se recibió el archivo de la factura.");
            }

            if (string.IsNullOrWhiteSpace(nombreArchivo))
            {
                return ResultadoOperacion.Fail(
                    "El archivo de la factura no tiene un nombre válido.");
            }

            var email = ConstruirEmailFacturaAuspiciante(pago);

            try
            {
                await _emailService.EnviarEmailConAdjuntoAsync(
                    emailOrganizador,
                    email.Asunto,
                    email.Cuerpo,
                    archivo,
                    nombreArchivo);
            }
            catch (Exception)
            {
                return ResultadoOperacion.Fail(
                    "No se pudo enviar la factura por correo electrónico.");
            }

            var resultadoModificacion =
                await _pagoAuspicianteService.ModificarPagoAuspiciante(idPago);

            if (!resultadoModificacion.Exito)
            {
                return ResultadoOperacion.Fail(
                    resultadoModificacion.Mensaje?? "No se pudo modificar el estado del pago.");
            }

            return ResultadoOperacion.Ok();
        }
        private (string Asunto, string Cuerpo) ConstruirEmailFacturaPagoEvento(
            PagoEvento pago)
        {
            var concepto = pago.TipoPagoEvento?.CantidadMeses != null
                ? $"{pago.TipoPagoEvento.CantidadMeses} mes(es)"
                : "Pago de evento";

            return ConstruirEmailComprobante(
                pago.idPago,
                pago.Evento?.titulo,
                pago.fechaPago,
                concepto,
                pago.importeFinal);
        }

        private (string Asunto, string Cuerpo) ConstruirEmailFacturaAuspiciante(
            PagoAuspiciante pago)
        {
            var concepto = pago.TipoPagoAuspiciante?.CantidadAuspiciantes != null
                ? $"{pago.TipoPagoAuspiciante.CantidadAuspiciantes} auspiciante(s)"
                : "Pago por auspiciantes";

            return ConstruirEmailComprobante(
                pago.idPagoAuspiciante,
                pago.Evento?.titulo,
                pago.fechaPago,
                concepto,
                pago.importeFinal);
        }

        private (string Asunto, string Cuerpo) ConstruirEmailComprobante(
            int idPago,
            string? nombreEvento,
            DateTime fechaPago,
            string concepto,
            decimal importe)
        {
            nombreEvento ??= "Evento no disponible";

            var asunto = $"Comprobante de pago #{idPago} - InffoEventos";

            
            var cuerpo = $@"
            <!DOCTYPE html>
            <html lang=""es"">
            <head>
                <meta charset=""UTF-8"">
                <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
            </head>

            <body style=""margin:0; padding:0; background-color:#f4f6f9; font-family:Arial, Helvetica, sans-serif; color:#333333;"">

                <div style=""max-width:650px; margin:30px auto; padding:15px;"">

                    <div style=""background-color:#ffffff; border:1px solid #e5e7eb; border-radius:12px; overflow:hidden;"">

                        <!-- Encabezado -->
                        <div style=""background-color:#212529; padding:25px; text-align:center;"">
                            <h1 style=""color:#ffffff; margin:0; font-size:24px;"">
                                InffoEventos
                            </h1>
                            <p style=""color:#ced4da; margin:8px 0 0; font-size:13px;"">
                                Comprobante de pago
                            </p>
                        </div>

                        <!-- Contenido -->
                        <div style=""padding:30px;"">

                            <div style=""text-align:center; margin-bottom:25px;"">
                                <div style=""font-size:42px; color:#198754;"">
                                    &#10003;
                                </div>

                                <h2 style=""color:#212529; margin:10px 0;"">
                                    ¡Pago recibido!
                                </h2>

                                <p style=""color:#666666; font-size:15px; line-height:1.6; margin:0;"">
                                    Muchas gracias por tu pago. La operación se ha procesado correctamente.
                                </p>
                            </div>

                            <!-- Importe destacado -->
                            <div style=""background-color:#f0f7ff; border:1px solid #d6e9ff; border-radius:8px; padding:20px; text-align:center; margin-bottom:25px;"">
                                <p style=""color:#555555; font-size:13px; margin:0 0 8px;"">
                                    Importe abonado
                                </p>

                                <h2 style=""color:#0d6efd; font-size:30px; margin:0;"">
                                    ${importe:N2}
                                </h2>

                                <p style=""color:#777777; font-size:12px; margin:8px 0 0;"">
                                    Pago N° #{idPago}
                                </p>
                            </div>

                            <!-- Datos del pago -->
                            <h3 style=""color:#212529; font-size:17px; margin-bottom:12px;"">
                                Detalles de la operación
                            </h3>

                            <table style=""border-collapse:collapse; width:100%; font-size:14px;"">

                                <tr>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee; color:#666666; width:40%;"">
                                        Número de pago
                                    </td>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee; font-weight:bold; color:#333333;"">
                                        #{idPago}
                                    </td>
                                </tr>

                                <tr>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee; color:#666666;"">
                                        Evento
                                    </td>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee; font-weight:bold;"">
                                        {nombreEvento}
                                    </td>
                                </tr>

                                <tr>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee; color:#666666;"">
                                        Fecha del pago
                                    </td>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee;"">
                                        {fechaPago:dd/MM/yyyy HH:mm}
                                    </td>
                                </tr>

                                <tr>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee; color:#666666;"">
                                        Concepto
                                    </td>
                                    <td style=""padding:12px 10px; border-bottom:1px solid #eeeeee;"">
                                        {concepto}
                                    </td>
                                </tr>

                                <tr>
                                    <td style=""padding:12px 10px; color:#666666;"">
                                        Estado
                                    </td>
                                    <td style=""padding:12px 10px; color:#198754; font-weight:bold;"">
                                        Aprobado
                                    </td>
                                </tr>

                            </table>

                            <!-- Información adicional -->
                            <div style=""background-color:#f8f9fa; border-radius:8px; padding:15px; margin-top:25px;"">
                                <p style=""font-size:13px; color:#666666; line-height:1.6; margin:0;"">
                                    <strong>Importante:</strong> El comprobante de pago correspondiente se encuentra adjunto a este correo. Te recomendamos conservarlo para futuras consultas.
                                </p>
                            </div>

                            <p style=""font-size:14px; color:#555555; line-height:1.6; margin-top:25px;"">
                                Gracias por confiar en <strong>InffoEventos</strong>.
                                ¡Esperamos que disfrutes de tu evento!
                            </p>

                        </div>

                        <!-- Pie -->
                        <div style=""background-color:#f8f9fa; border-top:1px solid #eeeeee; padding:20px; text-align:center;"">
                            <p style=""color:#777777; font-size:12px; margin:0 0 6px;"">
                                Equipo de InffoEventos
                            </p>

                            <p style=""color:#999999; font-size:11px; margin:0;"">
                                Toda la información de los eventos, en un solo lugar.
                            </p>
                        </div>

                    </div>
                </div>

            </body>
            </html>";

            return (asunto, cuerpo);
        }

    }
}