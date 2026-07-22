using InffoEventos.Services;
using InffoEventos.Services.Interfaces;

namespace InffoEventos.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<
            IUsuarioActualService,
            UsuarioActualService>();

        services.AddScoped<
            IEmailService,
            EmailService>();

        services.AddScoped<
            IAuthService,
            AuthService>();

        services.AddScoped<
            IEmailVerificationService,
            EmailVerificationService>();

        services.AddScoped<
            IRolService,
            RolService>();

        services.AddScoped<
            ITipoEventoService,
            TipoEventoService>();

        services.AddScoped<
            IUsuarioService,
            UsuarioService>();

        services.AddScoped<
            IPromocionService,
            PromocionService>();

        services.AddScoped<
            ITipoPagoEventoService,
            TipoPagoEventoService>();
        services.AddScoped<
            ITipoPagoAuspicianteService,
            TipoPagoAuspicianteService>();    

        services.AddScoped<
            IEventoService,
            EventoService>();

        services.AddScoped<
            IImagenPorDefectoService,
            ImagenPorDefectoService>();
        services.AddScoped<
            IPagoEventoService,
            PagoEventoService>();    
    

        services.AddScoped<
            Security.PasswordService>();

        services.AddHttpClient<
            IGeorefService,
            GeorefService>();

        services.AddHttpContextAccessor();

        services.AddMemoryCache();

        return services;
    }
}