using InffoEventos.Models;

namespace InffoEventos.Repositories.Interfaces
{
    public interface IUbicacionRepository
    {
        Task<Ubicacion?> BuscarAsync(
            string nombreLugar,
            string direccion,
            string ciudad,
            string provincia,
            string pais);

        Task CrearAsync(Ubicacion ubicacion);
        Task<Ubicacion?> ObtenerPorIdAsync(int idUbicacion);
        Task ActualizarAsync(Ubicacion ubicacion);
    }
}