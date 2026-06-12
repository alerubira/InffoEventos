namespace InffoEventos.DTOs.Georef
{
    public class GeorefProvinciaResponse
    {
        public List<ProvinciaGeorefDTO> provincias { get; set; } = [];
    }

    public class ProvinciaGeorefDTO
    {
        public string nombre { get; set; } = string.Empty;
    }
}