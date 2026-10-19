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
            ITipoDenunciaService,
            TipoDenunciaService>();

        services.AddScoped<
            IDenunciaService,
            DenunciaService>();

         services.AddScoped<
            IEnviarNotificacionDenunciaService,
            EnviarNotificacionDenunciaService>();        

        services.AddScoped<
            ITipoPagoAuspicianteService,
            TipoPagoAuspicianteService>();    

        services.AddScoped<
            IEventoService,
            EventoService>();
        services.AddScoped<
            IHomeService,
            HomeService>();    
         services.AddScoped<
            IAuspicianteService,
            AuspicianteService>();    

        services.AddScoped<
            IImagenPorDefectoService,
            ImagenPorDefectoService>();
        services.AddScoped<
            IPagoEventoService,
            PagoEventoService>();  
        services.AddScoped<
            IPagoAuspicianteService,
            PagoAuspicianteService>();

        services.AddScoped<
            IEnviarFacturaService,
            EnviarFacturaService>(); 

        services.AddScoped<
                    IEnviarNotificacionEstadoEventoService,
                    EnviarNotificacionEstadoEventoService>();             

        services.AddScoped<
                    IVencimientoEventoService,
                    VencimientoEventoService>();             

        services.AddScoped<
            IEventoUrlService,
            EventoUrlService>(); 

         services.AddScoped<
            INotificacionService,
            NotificacionService>();      

        services.AddScoped<
            IEnviarNotificacionSuscriptoresService,
            EnviarNotificacionSuscriptoresService>();

        services.AddScoped<
            ISuscripcionEventoService,
            SuscripcionEventoService>();

        services.AddScoped<
            IWebPushService,
            WebPushService>();    

       services.AddHostedService<
            VencimientoEventoBackgroundService>();                 
    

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
