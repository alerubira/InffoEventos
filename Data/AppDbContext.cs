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

            public DbSet<Rol> Role { get; set; }
    }
}