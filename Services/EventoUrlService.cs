using InffoEventos.Models;
using InffoEventos.Services.Interfaces;
namespace InffoEventos.Services
{
public class EventoUrlService : IEventoUrlService
{
    private readonly LinkGenerator _linkGenerator;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public EventoUrlService(
        LinkGenerator linkGenerator,
        IHttpContextAccessor httpContextAccessor)
    {
        _linkGenerator = linkGenerator;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultadoOperacion<string> GenerarEnlaceEvento(string slug)
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null)
        {
            return ResultadoOperacion<string>.Fail(
                "No existe un contexto HTTP disponible."
            );
        }

        var enlace = _linkGenerator.GetUriByName(
            httpContext,
            "EventoPublico",
            new { slug }
        );

        if (string.IsNullOrEmpty(enlace))
        {
            return ResultadoOperacion<string>.Fail(
                "No se pudo generar el enlace del evento."
            );
        }

        return ResultadoOperacion<string>.Ok(enlace);
    }
}
}