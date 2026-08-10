using InffoEventos.Services.Interfaces;
using InffoEventos.Models;
using InffoEventos.Constants;

namespace InffoEventos.Services
{
    public class FacturacionService : IFacturacionService
    {
        private readonly IEmailService _emailService;
        private readonly IPagoEventoService _pagoEventoService;

        public FacturacionService(IEmailService emailService, IPagoEventoService pagoEventoService)
        {
            _emailService = emailService;
            _pagoEventoService = pagoEventoService;
        }

        public async Task<ResultadoOperacion> SolicitarDatosFacturaPagoEventoAsync(int idPago)
        {

            var pagoEvento =await _pagoEventoService.ObtenerPagoEventoPorId(idPago);
            if (!pagoEvento.Exito || pagoEvento.Datos == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            var pago = pagoEvento.Datos;
             var organizador = pago.Evento?.Usuario;

            if (organizador == null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }

            var emailOrganizador = organizador.email;

            if (string.IsNullOrWhiteSpace(emailOrganizador))
            {
                return ResultadoOperacion.Fail("El organizador no tiene un email registrado.");
            }
             var email = ConstruirEmailSolicitudFactura(pago);

                await _emailService.EnviarEmailAsync(
                    organizador.email,
                    email.Asunto,
                    email.Cuerpo);

            return ResultadoOperacion.Ok();
        }
        private (string Asunto, string Cuerpo) ConstruirEmailSolicitudFactura(
        PagoEvento pago)
        {
             var nombreEvento = pago.Evento?.titulo ?? "Evento no disponible";

    var tipoPago = pago.TipoPagoEvento?.CantidadMeses != null
        ? $"{pago.TipoPagoEvento.CantidadMeses} mes(es)"
        : "Pago de evento";

    var asunto = $"Datos necesarios para emitir su factura - Pago #{pago.idPago}";

    var cuerpo = $@"
            <!DOCTYPE html>
            <html lang=""es"">
            <head>
                <meta charset=""UTF-8"">
            </head>
            <body style=""font-family: Arial, sans-serif; color: #333;"">

                <h2>Solicitud de datos para facturación</h2>

                <p>Hola,</p>

                <p>
                    Hemos registrado correctamente su pago y necesitamos algunos
                    datos para poder emitir la factura correspondiente.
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

                <h3>Datos necesarios para la factura</h3>

                <p>
                    Por favor, envíenos los siguientes datos:
                </p>

                <ul>
                    <li><strong>Razón social / Nombre completo</strong></li>
                    <li><strong>CUIT o CUIL</strong></li>
                    <li><strong>Domicilio fiscal</strong></li>
                    <li><strong>Condición frente al IVA</strong></li>
                    <li><strong>Tipo de comprobante requerido</strong></li>
                </ul>

                <p>
                    Estos datos serán utilizados exclusivamente para emitir la
                    factura correspondiente al pago indicado anteriormente.
                </p>

                <p>
                    Si ya ha realizado otros pagos, tenga en cuenta que esta solicitud
                    corresponde específicamente al <strong>pago #{pago.idPago}</strong>.
                </p>

                <p>
                    Muchas gracias.
                </p>

                <p>
                    <strong>Equipo de InffoEventos</strong>
                </p>

            </body>
            </html>";

         return (asunto, cuerpo);
        }
        public async Task<ResultadoOperacion> SolicitarDatosFacturaPagoAuspicianteAsync(int idPago)
        {
            // Acá posteriormente obtenemos:
            // - PagoAuspiciante
            // - Evento
            // - Organizador
            // - Email del organizador

            // Por ahora queda preparado el flujo.
            return ResultadoOperacion.Ok();
        }

    }
}