namespace InffoEventos.Services.Interfaces
{
    public interface IEmailService
    {
        Task EnviarEmailAsync(string destinatario, string asunto, string cuerpo);
        Task EnviarEmailConAdjuntoAsync(
            string destinatario,
            string asunto,
            string cuerpo,
            byte[] archivo,
            string nombreArchivo);
    }
}