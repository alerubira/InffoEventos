public interface IGeorefService
{
    Task<List<ProvinciaDTO>> ObtenerProvinciasAsync();

    Task<List<LocalidadDTO>> ObtenerLocalidadesAsync(
        string provincia);
}