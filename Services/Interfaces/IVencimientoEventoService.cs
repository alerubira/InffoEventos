using InffoEventos.Models;

namespace InffoEventos.Services.Interfaces
{
    public interface IVencimientoEventoService
    {
        Task<ResultadoOperacion> VerificarEventosVencidosAsync();
    }
}