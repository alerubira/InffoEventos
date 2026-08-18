using InffoEventos.Models;
public interface ITipoDenunciaService
{
    // Tipo de Denuncia
    Task<ResultadoOperacion<List<TipoDenuncia>?>> ObtenerTiposDenuncia();
    Task<ResultadoOperacion<TipoDenuncia?>> ObtenerTipoDenunciaPorId(int id);
    Task<ResultadoOperacion> CrearTipoDenuncia(TipoDenuncia model);
    Task<ResultadoOperacion> EditarTipoDenuncia(TipoDenuncia model);
    Task<ResultadoOperacion> EliminarTipoDenuncia(int id);
   // Task<Boolean> existeNombre(string nombre);


}