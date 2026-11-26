using System.Text.Json;
using InffoEventos.DTOs;
using InffoEventos.DTOs.Georef;
using InffoEventos.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace InffoEventos.Services
{
    public class GeorefService : IGeorefService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public GeorefService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

       public async Task<List<ProvinciaDTO>> ObtenerProvinciasAsync()
        {
            if (_cache.TryGetValue(
                "provincias_argentina",
                out List<ProvinciaDTO>? provincias))
            {
                return provincias!;
            }

            try
            {
                var response =
                    await _httpClient.GetAsync(
                        "https://apis.datos.gob.ar/georef/api/provincias");

                response.EnsureSuccessStatusCode();

                var json =
                    await response.Content.ReadAsStringAsync();

                var resultado =
                    JsonSerializer.Deserialize<GeorefProvinciaResponse>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

             provincias =
                    resultado?.provincias
                        .Select(p => new ProvinciaDTO
                        {
                            nombre = p.nombre
                        })
                        .OrderBy(p => p.nombre)
                        .ToList()
                    ?? [];

                if (provincias.Count > 0)
                {
                    _cache.Set(
                        "provincias_argentina",
                        provincias,
                        TimeSpan.FromDays(30));
                }

                return provincias;
            }
            catch (Exception)
            {
                return [];
            }
        }

      public async Task<List<LocalidadDTO>> ObtenerLocalidadesAsync(
            string provincia)
        {
            try
            {
                var response =
                    await _httpClient.GetAsync(
                        $"https://apis.datos.gob.ar/georef/api/localidades?provincia={Uri.EscapeDataString(provincia)}&max=5000");

                response.EnsureSuccessStatusCode();

                var json =
                    await response.Content.ReadAsStringAsync();

                var resultado =
                    JsonSerializer.Deserialize<GeorefLocalidadResponse>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                return resultado?.localidades
                    .Select(l => new LocalidadDTO
                    {
                        nombre = l.nombre
                    })
                    .OrderBy(l => l.nombre)
                    .ToList()
                    ?? [];
            }
            catch (Exception)
            {
                return [];
            }
        }
    }

}