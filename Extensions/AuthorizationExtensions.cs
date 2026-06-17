using System.Security.Claims;
using InffoEventos.Constants;

namespace InffoEventos.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddAuthorizationConfiguration(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("Administrador", policy =>
                policy.RequireClaim(
                    ClaimTypes.Role,
                    RolesSistema.Administrador.ToString()));

            options.AddPolicy("Organizador", policy =>
                policy.RequireClaim(
                    ClaimTypes.Role,
                    RolesSistema.Organizador.ToString()));

            options.AddPolicy("OrganizadorOAdministrador", policy =>
                policy.RequireAssertion(context =>
                    context.User.HasClaim(
                        ClaimTypes.Role,
                        RolesSistema.Administrador.ToString()) ||

                    context.User.HasClaim(
                        ClaimTypes.Role,
                        RolesSistema.Organizador.ToString())));
        });

        return services;
    }
}