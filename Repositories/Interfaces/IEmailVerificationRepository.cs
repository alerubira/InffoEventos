using InffoEventos.Models;

namespace InffoEventos.Repositories.Interfaces
{
    public interface IEmailVerificationRepository
    {
        Task GuardarCodigo(EmailVerificationCode entity);

        Task<EmailVerificationCode?> ObtenerCodigo(string email, string codigo);

        Task GuardarCambios();
    }
}