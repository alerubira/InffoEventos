namespace InffoEventos.Extensions;

public static class SessionConfigurationExtensions
{
    public static IServiceCollection AddSessionConfiguration(
        this IServiceCollection services)
    {
        services.AddDistributedMemoryCache();

        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(15);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        return services;
    }
}