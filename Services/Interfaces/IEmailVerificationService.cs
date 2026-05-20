using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface IEmailVerificationService
    {
        Task<ResultadoOperacion> GenerarCodigo(string email);

        Task<ResultadoOperacion> ValidarCodigo(string email, string codigo);

        Task<ResultadoOperacion> ReenviarCodigo(string email);
    }
}