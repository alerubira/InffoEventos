using InffoEventos.Models;
public interface IDenunciaRepository
{
    // Denuncia
    Task<List<Denuncia>?> ObtenerDenuncias();
     Task<List<Denuncia>?> ObtenerDenunciasActivas();
      Task<List<Denuncia>?> ObtenerDenunciasInactivas();
    Task<Denuncia?> ObtenerDenunciaPorId(int id);
    Task<Denuncia?> CrearDenuncia(Denuncia model);
    Task<Denuncia?> EditarDenuncia(Denuncia model);


}