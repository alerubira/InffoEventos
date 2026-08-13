using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using InffoEventos.Models;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task EnviarEmailAsync(string destinatario, string asunto, string cuerpo)
        {
            using var smtpClient = new SmtpClient(_settings.SmtpServer)
            {
                Port = _settings.Port,
                Credentials = new NetworkCredential(
                    _settings.FromAddress,
                    _settings.Password
                ),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(
                    _settings.FromAddress,
                    _settings.DisplayName
                ),
                Subject = asunto,
                Body = cuerpo,
                IsBodyHtml = true
            };

            mailMessage.To.Add(destinatario);

            await smtpClient.SendMailAsync(mailMessage);
        }
        public async Task EnviarEmailConAdjuntoAsync(
            string destinatario,
            string asunto,
            string cuerpo,
            byte[] archivo,
            string nombreArchivo)
        {
            using var smtpClient = new SmtpClient(_settings.SmtpServer)
            {
                Port = _settings.Port,
                Credentials = new NetworkCredential(
                    _settings.FromAddress,
                    _settings.Password
                ),
                EnableSsl = true
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(
                    _settings.FromAddress,
                    _settings.DisplayName
                ),
                Subject = asunto,
                Body = cuerpo,
                IsBodyHtml = true
            };

            mailMessage.To.Add(destinatario);

            using var stream = new MemoryStream(archivo);

            var attachment = new Attachment(
                stream,
                nombreArchivo,
                "application/pdf"
            );

            mailMessage.Attachments.Add(attachment);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}