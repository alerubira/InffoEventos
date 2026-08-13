using InffoEventos.Models;
namespace InffoEventos.Services.Interfaces
{
    public interface IEnviarFacturaService
    {
    
        Task<ResultadoOperacion> EnviarFacturaPagoEventoAsync(
            int idPago,
            byte[] archivo,
            string nombreArchivo);

        Task<ResultadoOperacion> EnviarFacturaPagoAuspicianteAsync(
            int idPago,
            byte[] archivo,
            string nombreArchivo);
    
    }
}