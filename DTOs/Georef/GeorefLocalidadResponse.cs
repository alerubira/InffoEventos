namespace InffoEventos.DTOs.Georef
{
    public class GeorefLocalidadResponse
    {
        public List<LocalidadGeorefDTO> localidades { get; set; } = [];
    }

    public class LocalidadGeorefDTO
    {
        public string nombre { get; set; } = string.Empty;
    }
}