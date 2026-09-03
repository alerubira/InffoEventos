using InffoEventos.Repositories;
using InffoEventos.Repositories.Interfaces;

namespace InffoEventos.Extensions;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthRepository, AuthRepository>();

        services.AddScoped<
            IEmailVerificationRepository,
            EmailVerificationRepository>();

        services.AddScoped<
            IRolRepository,
            RolRepository>();

        services.AddScoped<
            ITipoEventoRepository,
            TipoEventoRepository>();

        services.AddScoped<
            ITipoDenunciaRepository,
            TipoDenunciaRepository>(); 

         services.AddScoped<
            IDenunciaRepository,
            DenunciaRepository>();       

        services.AddScoped<
            IUsuarioRepository,
            UsuarioRepository>();

        services.AddScoped<
            IPromocionRepository,
            PromocionRepository>();

        services.AddScoped<
            ITipoPagoEventoRepository,
            TipoPagoEventoRepository>();
            
        services.AddScoped<
            ITipoPagoAuspicianteRepository,
            TipoPagoAuspicianteRepository>();    

        services.AddScoped<
            IEventoRepository,
            EventoRepository>();

        services.AddScoped<
            IUbicacionRepository,
            UbicacionRepository>();

        services.AddScoped<
            IPagoEventoRepository,
            PagoEventoRepository>(); 
        services.AddScoped<
            IPagoAuspicianteRepository,
            PagoAuspicianteRepository>(); 
        services.AddScoped<
            IAuspicianteRepository,
            AuspicianteRepository>(); 

        services.AddScoped<
            INotificacionRepository,
            NotificacionRepository>();               

        services.AddScoped<
            ISuscripcionEventoRepository,
            SuscripcionEventoRepository>();

        return services;
    }
}
