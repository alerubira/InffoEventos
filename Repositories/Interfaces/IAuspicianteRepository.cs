using InffoEventos.Models;


    public interface IAuspicianteRepository
    {
        Task <Auspiciante> CrearAsync(Auspiciante auspiciante);
        Task GuardarCambiosAsync();
       // Task<bool> ExisteSlugAsync(string slug);
        Task<List<Auspiciante>> ObtenerPorEvento(int idEvento);
        Task<Auspiciante?> ObtenerAuspicianteCompleto(int idAuspiciante);
        Task<bool> ActualizarAuspicianteAsync(Auspiciante auspiciante);
        Task<int> ContarAuspiciantesPorEvento(int idEvento);
        Task<Boolean> EliminarAuspiciante(int idAuspiciante);
    }
