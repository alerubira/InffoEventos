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
        private (string Asunto, string Cuerpo) ConstruirEmailFacturaPagoEvento(
            PagoEvento pago)
        {
            var nombreEvento = pago.Evento?.titulo ?? "Evento no disponible";

            var tipoPago = pago.TipoPagoEvento?.CantidadMeses != null
                ? $"{pago.TipoPagoEvento.CantidadMeses} mes(es)"
                : "Pago de evento";

            var asunto =
                $"Comprobante de pago #{pago.idPago} - InffoEventos";

            var cuerpo = $@"
                <!DOCTYPE html>
                <html lang=""es"">
                <head>
                    <meta charset=""UTF-8"">
                </head>

                <body style=""font-family: Arial, sans-serif; color: #333;"">

                    <h2>Comprobante de pago</h2>

                    <p>Hola,</p>

                    <p>
                        Muchas gracias por su pago.
                    </p>

                    <p>
                        Adjuntamos el comprobante correspondiente al
                        pago <strong>#{pago.idPago}</strong>.
                    </p>

                    <h3>Datos del pago</h3>

                    <table style=""border-collapse: collapse; width: 100%; max-width: 600px;"">

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Número de pago</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                #{pago.idPago}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Evento</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                {nombreEvento}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Fecha del pago</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                {pago.fechaPago:dd/MM/yyyy HH:mm}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Concepto</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                {tipoPago}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Importe</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                ${pago.importeFinal:N2}
                            </td>
                        </tr>

                    </table>

                    <p>
                        El comprobante correspondiente se encuentra
                        adjunto a este correo.
                    </p>

                    <p>
                        Muchas gracias por confiar en InffoEventos.
                    </p>

                    <p>
                        Saludos,<br>
                        <strong>Equipo de InffoEventos</strong>
                    </p>

                </body>
                </html>";

            return (asunto, cuerpo);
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
        private (string Asunto, string Cuerpo) ConstruirEmailFacturaAuspiciante(
            PagoAuspiciante pago)
        {
            var nombreEvento = pago.Evento?.titulo ?? "Evento no disponible";

            var tipoPago = pago.TipoPagoAuspiciante?.CantidadAuspiciantes != null
                ? $"{pago.TipoPagoAuspiciante.CantidadAuspiciantes} auspiciante(s)"
                : "Pago por auspiciantes";

            var asunto =
                $"Comprobante de pago #{pago.idPagoAuspiciante} - InffoEventos";

            var cuerpo = $@"
                <!DOCTYPE html>
                <html lang=""es"">
                <head>
                    <meta charset=""UTF-8"">
                </head>

                <body style=""font-family: Arial, sans-serif; color: #333;"">

                    <h2>Comprobante de pago</h2>

                    <p>Hola,</p>

                    <p>
                        Muchas gracias por su pago.
                    </p>

                    <p>
                        Adjuntamos el comprobante correspondiente al
                        pago <strong>#{pago.idPagoAuspiciante}</strong>.
                    </p>

                    <h3>Datos del pago</h3>

                    <table style=""border-collapse: collapse; width: 100%; max-width: 600px;"">

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Número de pago</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                #{pago.idPagoAuspiciante}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Evento</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                {nombreEvento}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Fecha del pago</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                {pago.fechaPago:dd/MM/yyyy HH:mm}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Concepto</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                {tipoPago}
                            </td>
                        </tr>

                        <tr>
                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                <strong>Importe</strong>
                            </td>

                            <td style=""padding: 8px; border: 1px solid #ddd;"">
                                ${pago.importeFinal:N2}
                            </td>
                        </tr>

                    </table>

                    <p>
                        El comprobante correspondiente se encuentra
                        adjunto a este correo.
                    </p>

                    <p>
                        Muchas gracias por confiar en InffoEventos.
                    </p>

                    <p>
                        Saludos,<br>
                        <strong>Equipo de InffoEventos</strong>
                    </p>

                </body>
                </html>";

            return (asunto, cuerpo);
        }

    }
}