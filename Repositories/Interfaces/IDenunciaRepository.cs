using InffoEventos.Models;
public interface IDenunciaRepository
{
    // Denuncia
    Task<List<Denuncia>?> ObtenerDenuncias();
    Task<Denuncia?> ObtenerDenunciaPorId(int id);
    Task<Denuncia?> CrearDenuncia(Denuncia model);
    Task<Denuncia?> EditarDenuncia(Denuncia model);


}