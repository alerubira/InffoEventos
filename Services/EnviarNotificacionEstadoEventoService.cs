using InffoEventos.Services.Interfaces;
using InffoEventos.Models;
using InffoEventos.Constants;
using InffoEventos.Enums;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Data;

namespace InffoEventos.Services
{
    public class EnviarNotificacionEstadoEventoService : IEnviarNotificacionEstadoEventoService
    {
        private readonly IEmailService _emailService;
       

        public EnviarNotificacionEstadoEventoService(IEmailService emailService)
        {
            _emailService = emailService;
        }
        public async Task<ResultadoOperacion> EnviarNotificacionOrganizadorAsync(
            string titulo,EstadoEvento estado,string email,MotivoVencimientoEvento? motivoVencimiento)
        {
            var (asunto,cuerpo) =ConstruirEmailNotificacionEstado(titulo,estado,motivoVencimiento);
             try
            {
                await _emailService.EnviarEmailAsync(
                    email,
                    asunto,
                    cuerpo
                );
            }
            catch (Exception)
            {
                return ResultadoOperacion.Fail(
                    "No se pudo enviar el correo electrónico al Usuario.");
            }
            return ResultadoOperacion.Ok(MensajesSistema.EXITO);
        } 
        private (string Asunto, string Cuerpo) ConstruirEmailNotificacionEstado(
                string titulo,
                EstadoEvento estado,
                MotivoVencimientoEvento? motivoVencimiento)
            {
                string asunto;
                string mensaje;
                string detalle;
                string colorFondo;
                string colorBorde;

                switch (estado)
                {
                    case EstadoEvento.Publicado:

                        asunto = $"Su evento ha sido publicado - {titulo}";

                        mensaje = $@"
                            Le informamos que el evento <strong>{titulo}</strong>
                            ha sido <strong>publicado correctamente</strong> en InffoEventos.";

                        detalle = @"
                            El evento ya se encuentra disponible para los usuarios de la
                            plataforma y podrá ser consultado públicamente.";

                        colorFondo = "#d4edda";
                        colorBorde = "#c3e6cb";

                        break;

                    case EstadoEvento.Vencido:

                        asunto = $"Su evento ha vencido - {titulo}";

                        switch (motivoVencimiento)
                        {
                            case MotivoVencimientoEvento.FechaEvento:

                                mensaje = $@"
                                    Le informamos que el evento <strong>{titulo}</strong>
                                    ha pasado al estado <strong>Vencido</strong> debido a que
                                    la fecha programada para su realización ya ha finalizado.";

                                detalle = @"
                                    La fecha del evento ya ha pasado y, por este motivo,
                                    el evento dejará de considerarse vigente en la plataforma.";

                                break;

                            case MotivoVencimientoEvento.FinPublicacion:

                                mensaje = $@"
                                    Le informamos que el evento <strong>{titulo}</strong>
                                    ha pasado al estado <strong>Vencido</strong> debido a que
                                    ha finalizado el período de publicación contratado.";

                                detalle = @"
                                    El período durante el cual el evento podía permanecer
                                    publicado en la plataforma ha finalizado.";

                                break;

                            default:

                                mensaje = $@"
                                    Le informamos que el evento <strong>{titulo}</strong>
                                    ha pasado al estado <strong>Vencido</strong>.";

                                detalle = @"
                                    El evento ya no se encuentra vigente en la plataforma.";

                                break;
                        }

                        colorFondo = "#e2e3e5";
                        colorBorde = "#d6d8db";

                    break;

                    case EstadoEvento.Cancelado:

                        asunto = $"Su evento - {titulo}- ha sido cancelado ";

                        mensaje = $@"
                            Le informamos que el evento <strong>{titulo}</strong>
                            ha sido marcado como <strong>Cancelado</strong> por un administrador
                            de InffoEventos.";

                        detalle = @"
                            El evento ya no se encuentra disponible como evento activo
                            en la plataforma.";

                        colorFondo = "#f8d7da";
                        colorBorde = "#f5c6cb";

                        break;

                    case EstadoEvento.Suspendido_Momentaneamente:

                        asunto = $"Suspensión temporal de su evento - {titulo}";

                        mensaje = $@"
                            Le informamos que el evento <strong>{titulo}</strong>
                            ha sido <strong>suspendido temporalmente</strong> por un
                            administrador de InffoEventos.";

                        detalle = @"
                            Durante este período, el evento permanecerá temporalmente
                            fuera de publicación mientras se realiza la revisión correspondiente.
                            La suspensión es de carácter temporal y no implica necesariamente
                            la cancelación definitiva del evento.";

                        colorFondo = "#fff3cd";
                        colorBorde = "#ffeeba";

                        break;
                    case EstadoEvento.VencidoNotificadoPreEliminacion:

                        asunto = $"Aviso de Posible eliminacion del evento - {titulo}";

                        mensaje = $@"
                            Le informamos que el evento <strong>{titulo}</strong>
                            lleva <strong>{CantidadDias.DiasEliminable} días</strong> vencido";

                        detalle = @"
                            Si desea continuar publicando el evento, 
                            por favor actualice su información y 
                            notifique al Equipo de InffoEventos.
                            De lo contrario, el evento será eliminado de la plataforma";

                        colorFondo = "#fff3cd";
                        colorBorde = "#ffeeba";

                        break;
                    case EstadoEvento.Eliminado:

                        asunto = $"Su evento  - {titulo}- ha sido Borrado";

                        mensaje = $@"
                            Le informamos que el evento <strong>{titulo}</strong>
                            ha sido Borrado por un administrador
                            de InffoEventos.";

                        detalle = @"
                            El evento ya no se encuentra disponible en la plataforma y toda su información ha sido eliminada
                            de la plataforma.";

                        colorFondo = "#f8d7da";
                        colorBorde = "#f5c6cb";

                        break;    
    

                    default:

                        asunto = $"Actualización del estado de su evento - {titulo}";

                        mensaje = $@"
                            Le informamos que el estado del evento
                            <strong>{titulo}</strong> ha sido actualizado.";

                        detalle = @"
                            Puede ingresar a InffoEventos para consultar la información
                            actualizada de su evento.";

                        colorFondo = "#e2e3e5";
                        colorBorde = "#d6d8db";

                        break;
                }

                var cuerpo = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; color: #333; background-color: #f5f5f5;'>

                        <div style='max-width: 650px; margin: 20px auto;
                                    background-color: #ffffff;
                                    border: 1px solid #ddd;
                                    border-radius: 8px;
                                    overflow: hidden;'>

                            <div style='background-color: #343a40;
                                        color: #ffffff;
                                        padding: 25px;
                                        text-align: center;'>

                                <h2 style='margin: 0;'>
                                    Actualización de su evento
                                </h2>

                            </div>

                            <div style='padding: 30px;'>

                                <p>
                                    Estimado/a organizador/a,
                                </p>

                                <p>
                                    {mensaje}
                                </p>

                                <div style='background-color: {colorFondo};
                                            border: 1px solid {colorBorde};
                                            border-radius: 5px;
                                            padding: 18px;
                                            margin: 25px 0;'>

                                    <h3 style='margin-top: 0;'>
                                        Estado del evento
                                    </h3>

                                    <p style='margin-bottom: 0;'>
                                        <strong>Evento:</strong> {titulo}<br>
                                        <strong>Estado actual:</strong> {ObtenerNombreEstado(estado)}
                                    </p>

                                </div>

                                <p>
                                    {detalle}
                                </p>

                                <p>
                                    Si necesita realizar alguna modificación o tiene dudas
                                    respecto al estado de su evento, puede ingresar a la
                                    plataforma y revisar la información correspondiente.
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
            private string ObtenerNombreEstado(EstadoEvento estado)
            {
                return estado switch
                {
                    EstadoEvento.Publicado => "Publicado",
                    EstadoEvento.Vencido => "Vencido",
                    EstadoEvento.Cancelado => "Cancelado",
                    EstadoEvento.Suspendido_Momentaneamente => "Suspendido momentáneamente",
                    EstadoEvento.VencidoNotificadoPreEliminacion => "Vencido (notificado antes de eliminación)",
                    EstadoEvento.Eliminado => "Eliminado (Se borro toda la información del evento)",
                    _ => estado.ToString()
                };
            }
        }
}