using Microsoft.EntityFrameworkCore;
using InffoEventos.Data;
using InffoEventos.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using InffoEventos.Models;
using InffoEventos.Services;    
using InffoEventos.Services.Interfaces;
using InffoEventos.Repositories;
using InffoEventos.Repositories.Interfaces;
using System.Security.Claims;
using InffoEventos.Constants;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";

        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(15);

        options.Cookie.HttpOnly = true;

        options.Cookie.IsEssential = true;
    });
builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("Administrador", policy =>
            policy.RequireClaim(ClaimTypes.Role, RolesSistema.Administrador.ToString()));
         options.AddPolicy("Organizador", policy =>
            policy.RequireClaim(ClaimTypes.Role, RolesSistema.Organizador.ToString()));  
        options.AddPolicy("OrganizadorOAdministrador", policy =>
        policy.RequireAssertion(context =>
            context.User.HasClaim(
                ClaimTypes.Role,
                RolesSistema.Administrador.ToString()) ||
            context.User.HasClaim(
                ClaimTypes.Role,
                RolesSistema.Organizador.ToString())));    
         
    }); 
           
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings")
    );    
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<
    IUsuarioActualService,
    UsuarioActualService>();
builder.Services.AddScoped<IEmailService, EmailService>(); 
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>(); 
builder.Services.AddScoped<IEmailVerificationRepository, EmailVerificationRepository>();
builder.Services.AddScoped<IEmailVerificationService, EmailVerificationService>();
builder.Services.AddScoped<IRolRepository, RolRepository>();
builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<ITipoEventoRepository, TipoEventoRepository>();
builder.Services.AddScoped<ITipoEventoService, TipoEventoService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IPromocionRepository, PromocionRepository>();
builder.Services.AddScoped<IPromocionService, PromocionService>();
builder.Services.AddScoped<ITipoPagoEventoRepository, TipoPagoEventoRepository>();
builder.Services.AddScoped<ITipoPagoEventoService, TipoPagoEventoService>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IUbicacionRepository, UbicacionRepository>();
builder.Services.AddScoped<IEventoService, EventoService>();
builder.Services.AddScoped<PasswordService>();
builder.Services.AddHttpClient<IGeorefService, GeorefService>();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
app.UseStaticFiles();
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
