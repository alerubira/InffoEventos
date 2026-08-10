using InffoEventos.Models;
namespace InffoEventos.Services.Interfaces
{
    public interface IFacturacionService
    {
        Task<ResultadoOperacion> SolicitarDatosFacturaPagoEventoAsync(int idPago);

        Task<ResultadoOperacion> SolicitarDatosFacturaPagoAuspicianteAsync(int idPago);
    }
}