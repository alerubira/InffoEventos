using InffoEventos.Services.Interfaces;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Enums;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Data;

namespace InffoEventos.Services
{
    public class EnviarNotificacionDenunciaService : IEnviarNotificacionDenunciaService
    {
        private readonly IEmailService _emailService;
        private readonly IDenunciaService _denunciaService;
        private readonly IEventoService _eventoService;
         private readonly AppDbContext _context;

        public EnviarNotificacionDenunciaService(IEmailService emailService,
         IDenunciaService denunciaService,
         IEventoService eventoService,
         AppDbContext context)
        {
            _emailService = emailService;
            _denunciaService = denunciaService;
            _eventoService = eventoService;
            _context =context;
        }
        public async Task<ResultadoOperacion> EnviarNotificacionDenuncianteAsync(int idDenuncia)
        {
            var denuncia = await _denunciaService.ObtenerDenunciaPorId(idDenuncia);
            if (!denuncia.Exito||denuncia.Datos== null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if(denuncia.Datos.activa==false)
            {
                return ResultadoOperacion.Fail("La denuncia ya fue procesada.");
            }
            var emailDenunciante = denuncia.Datos.emailDenunciante;

            if (string.IsNullOrWhiteSpace(emailDenunciante))
            {
                return ResultadoOperacion.Fail(
                    "El denunciante no tiene un email registrado.");
            }
            var evento= await _eventoService.ObtenerEventoCompleto(denuncia.Datos.idEvento);
            if(!evento.Exito||evento.Datos==null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            var email=ConstruirEmailDenunciante(denuncia.Datos,evento.Datos);
             try
            {
                await _emailService.EnviarEmailAsync(
                    denuncia.Datos.emailDenunciante,
                    email.Asunto,
                    email.Cuerpo
                );
            }
            catch (Exception)
            {
                return ResultadoOperacion.Fail(
                    "No se pudo enviar el correo electrónico al denunciante.");
            }
            var modificacionDenuncia=await _denunciaService.EditarDenuncia(denuncia.Datos.idDenuncia);
            if(!modificacionDenuncia.Exito)
                 return ResultadoOperacion.Fail("Fallo en la modificacion del estado de la denuncia");

            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        public async Task<ResultadoOperacion> EnviarNotificacionDenunciadoAsync(int idDenuncia)
        {
            var denuncia = await _denunciaService.ObtenerDenunciaPorId(idDenuncia);
            if (!denuncia.Exito||denuncia.Datos== null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            if(denuncia.Datos.activa==false)
            {
                return ResultadoOperacion.Fail("La denuncia ya fue procesada.");
            }
            var evento= await _eventoService.ObtenerEventoCompleto(denuncia.Datos.idEvento);
            if(!evento.Exito||evento.Datos==null)
            {
                return ResultadoOperacion.Fail(MensajesSistema.ObjetoNoEncontrado);
            }
            var emailDenunciado = evento.Datos.Usuario!.email;

            if (string.IsNullOrWhiteSpace(emailDenunciado))
            {
                return ResultadoOperacion.Fail(
                    "El denunciante no tiene un email registrado.");
            }
            var email=ConstruirEmailDenunciado(denuncia.Datos,evento.Datos);
             try
            {
                await _emailService.EnviarEmailAsync(
                    emailDenunciado,
                    email.Asunto,
                    email.Cuerpo
                );
            }
            catch (Exception)
            {
                return ResultadoOperacion.Fail(
                    "No se pudo enviar el correo electrónico al denunciante.");
            }
            await using var transaction =
               await _context.Database.BeginTransactionAsync();

            try
            {
                denuncia.Datos.activa = false;
                evento.Datos.estadoEvento = EstadoEvento.Suspendido_Momentaneamente;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();

                return ResultadoOperacion.Fail(
                    "No se pudieron actualizar los estados de la denuncia y del Evento,pero se envio el email.");
            }

            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        }
        private (string Asunto, string Cuerpo) ConstruirEmailDenunciado(
                Denuncia denuncia,
                Evento evento)
            {
                var asunto = $"Aviso de suspensión temporal del evento - {evento.titulo}";

                var cuerpo = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #333; background-color: #f5f5f5;'>
                        
                        <div style='max-width: 650px; margin: 20px auto; 
                                    background-color: #ffffff;
                                    border: 1px solid #ddd; 
                                    border-radius: 8px; 
                                    overflow: hidden;'>

                            <div style='background-color: #343a40; color: #ffffff; 
                                        padding: 25px; text-align: center;'>
                                <h2 style='margin: 0;'>Aviso sobre su evento</h2>
                            </div>

                            <div style='padding: 30px;'>

                                <p>Estimado/a organizador/a,</p>

                                <p>
                                    Le informamos que hemos recibido una denuncia relacionada
                                    con el evento <strong>{evento.titulo}</strong>.
                                </p>

                                <p>
                                    Como medida preventiva, el evento ha sido
                                    <strong>deshabilitado temporalmente</strong> mientras se
                                    realiza la revisión correspondiente.
                                </p>

                                <h3 style='color: #343a40;'>Datos de la denuncia</h3>

                                <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>

                                    <tr>
                                        <td style='padding: 10px; border-bottom: 1px solid #ddd; width: 40%;'>
                                            <strong>Evento:</strong>
                                        </td>
                                        <td style='padding: 10px; border-bottom: 1px solid #ddd;'>
                                            {evento.titulo}
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style='padding: 10px; border-bottom: 1px solid #ddd;'>
                                            <strong>Tipo de denuncia:</strong>
                                        </td>
                                        <td style='padding: 10px; border-bottom: 1px solid #ddd;'>
                                            {denuncia.TipoDenuncia?.nombre ?? "No especificado"}
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style='padding: 10px; border-bottom: 1px solid #ddd;'>
                                            <strong>Fecha de recepción:</strong>
                                        </td>
                                        <td style='padding: 10px; border-bottom: 1px solid #ddd;'>
                                            {denuncia.fecha:dd/MM/yyyy HH:mm}
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style='padding: 10px; vertical-align: top;'>
                                            <strong>Motivo informado:</strong>
                                        </td>
                                        <td style='padding: 10px;'>
                                            {denuncia.descripcion ?? "No Proporcionada"}
                                        </td>
                                    </tr>

                                </table>

                                <div style='background-color: #fff3cd; 
                                            border: 1px solid #ffeeba; 
                                            border-radius: 5px; 
                                            padding: 15px; 
                                            margin: 20px 0;'>

                                    <strong>¿Qué puede hacer?</strong>

                                    <p style='margin: 10px 0 0 0;'>
                                        Puede revisar y modificar el contenido de su evento
                                        para adecuarlo a las condiciones de publicación
                                        de nuestra plataforma.
                                    </p>

                                </div>

                                <p>
                                    Una vez realizadas las modificaciones que considere
                                    necesarias, podrá solicitar la revisión correspondiente.
                                    <strong>La habilitación nuevamente del evento queda
                                    sujeta a la evaluación y aprobación de un administrador
                                    de InffoEventos.</strong>
                                </p>

                                <p>
                                    La modificación del contenido por parte del organizador
                                    no implica la reactivación automática del evento.
                                </p>

                                <p>
                                    Si considera que la denuncia puede haber sido realizada
                                    por error o necesita realizar alguna aclaración,
                                    le recomendamos ponerse en contacto con nuestro equipo
                                    de administración.
                                </p>

                                <p style='margin-top: 30px;'>
                                    Atentamente,<br>
                                    <strong>Equipo de InffoEventos</strong>
                                </p>

                            </div>

                            <div style='background-color: #f8f9fa; 
                                        padding: 15px; 
                                        text-align: center; 
                                        font-size: 12px; 
                                        color: #777;'>

                                Este es un mensaje automático de InffoEventos.
                                Por favor, no responda directamente a este correo.

                            </div>

                        </div>

                    </body>
                    </html>";

                return (asunto, cuerpo);
            }
       private (string Asunto, string Cuerpo) ConstruirEmailDenunciante(
                Denuncia denuncia,
                Evento evento)
            {
                var asunto = $"Resultado de su denuncia - {evento.titulo}";

                var cuerpo = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #333;'>
                        
                        <div style='max-width: 600px; margin: auto; 
                                    border: 1px solid #ddd; border-radius: 8px; 
                                    overflow: hidden;'>

                            <div style='background-color: #343a40; color: white; 
                                        padding: 20px; text-align: center;'>
                                <h2 style='margin: 0;'>Resultado de su denuncia</h2>
                            </div>

                            <div style='padding: 25px;'>

                                <p>Hola,</p>

                                <p>
                                    Le informamos que hemos finalizado la revisión de la 
                                    denuncia realizada sobre el evento 
                                    <strong>{evento.titulo}</strong>.
                                </p>

                                <p>
                                    Luego de analizar la información proporcionada, 
                                    <strong>la denuncia no ha sido considerada procedente</strong>
                                    y, por este motivo, no se dará curso favorable a la misma.
                                </p>

                                <h3 style='color: #343a40;'>Datos de la denuncia</h3>

                                <table style='width: 100%; border-collapse: collapse;'>
                                    <tr>
                                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>
                                            <strong>Evento:</strong>
                                        </td>
                                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>
                                            {evento.titulo}
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>
                                            <strong>Tipo de denuncia:</strong>
                                        </td>
                                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>
                                            {denuncia.TipoDenuncia?.nombre ?? "No especificado"}
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>
                                            <strong>Fecha:</strong>
                                        </td>
                                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>
                                            {denuncia.fecha:dd/MM/yyyy HH:mm}
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style='padding: 8px; vertical-align: top;'>
                                            <strong>Descripción:</strong>
                                        </td>
                                        <td style='padding: 8px;'>
                                            {denuncia.descripcion ?? "No Especificada"}
                                        </td>
                                    </tr>
                                </table>

                                <p style='margin-top: 25px;'>
                                    Agradecemos el tiempo dedicado a informar esta situación.
                                    Su colaboración contribuye a mantener la calidad y 
                                    seguridad de nuestra plataforma.
                                </p>

                                <p>
                                    Atentamente,<br>
                                    <strong>Equipo de InffoEventos</strong>
                                </p>

                            </div>

                            <div style='background-color: #f8f9fa; padding: 15px; 
                                        text-align: center; font-size: 12px; color: #777;'>
                                Este es un mensaje automático. Por favor, no responda 
                                directamente a este correo.
                            </div>

                        </div>

                    </body>
                    </html>";

                return (asunto, cuerpo);
            }
        }
}