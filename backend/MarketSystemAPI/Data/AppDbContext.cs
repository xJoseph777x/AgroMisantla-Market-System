using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Tablas
    public DbSet<Persona> Personas { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Vendedor> Vendedores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas las clases que hereden de IEntityTypeConfiguration automáticamente
        // Cada archivo dentro de configuraciones debe implementar IEntityTypeConfiguration<T> 
        // para que esta función los detecte y aplique las configuraciones correspondientes en todo los demás modelos.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}