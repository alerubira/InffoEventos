using Microsoft.EntityFrameworkCore;
using InffoEventos.Models;

namespace InffoEventos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }
            public DbSet<Usuario> Usuario { get; set; }

            public DbSet<Rol> Rol { get; set; }
            public DbSet<TipoDenuncia> TipoDenuncia { get; set; }
            public DbSet<Promocion> Promocion { get; set; }
            public DbSet<Denuncia> Denuncia { get; set; }
            public DbSet<TipoPagoEvento> TipoPagoEvento { get; set; }
            public DbSet<TipoPagoAuspiciante> TipoPagoAuspiciante {get ; set;}
            public DbSet<PagoEvento> PagoEvento { get; set; }
             public DbSet<PagoAuspiciante> PagoAuspiciante { get; set; }
             public DbSet<DatosFacturacion> DatosFacturacion { get; set; }
            public DbSet<TipoEvento> TipoEvento { get; set; }
            public DbSet<Evento> Evento { get; set; }
             public DbSet<Ubicacion> Ubicacion { get; set; }
            public DbSet<Auspiciante> Auspiciante { get; set; }
            public DbSet<Notificacion> Notificacion { get; set; }
            public DbSet<Suscriptor> Suscriptor { get; set; }
            public DbSet<SuscriptorEvento> SuscriptorEvento { get; set; }
            public DbSet<SuscripcionPush> SuscripcionPush { get; set; }

            public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
            public DbSet<EmailVerificationCode> EmailVerificationCodes { get; set; }
    }
}