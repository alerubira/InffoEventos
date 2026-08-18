using InffoEventos.Models;
public interface ITipoDenunciaRepository
{
    // Tipo de Denuncia
    Task<List<TipoDenuncia>?> ObtenerTiposDenuncia();
    Task<TipoDenuncia?> ObtenerTipoDenunciaPorId(int id);
    Task<TipoDenuncia?> CrearTipoDenuncia(TipoDenuncia model);
    Task<TipoDenuncia?> EditarTipoDenuncia(TipoDenuncia model);
     Task<Boolean> EliminarTipoDenuncia(int id);
    Task<Boolean> existeNombre(string nombre);
    Task<Boolean> ExisteNombreExceptoId(string nombre, int idTipoDenuncia);


}