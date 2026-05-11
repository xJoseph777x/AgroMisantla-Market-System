using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ================================================================
    // TABLAS COMPARTIDAS — BASE DEL SISTEMA
    // No modificar sin avisar al equipo
    // ================================================================
    public DbSet<Persona> Personas { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Telefono> Telefonos { get; set; }
    public DbSet<TipoTelefono> TiposTelefono { get; set; }
    public DbSet<Direccion> Direcciones { get; set; }

    // ================================================================
    // TABLAS MOBILE — Joseph
    // Registro y login de clientes desde la app
    // ================================================================
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Vendedor> Vendedores { get; set; }

    // ================================================================
    // TABLAS WEB — Compañero
    // Agregar aquí los DbSets nuevos para la parte web
    // Ejemplo:
    // public DbSet<Producto> Productos { get; set; }
    // public DbSet<Categoria> Categorias { get; set; }
    // public DbSet<Imagen> Imagenes { get; set; }
    // ================================================================
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Imagen> Imagenes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas las clases que hereden de IEntityTypeConfiguration automáticamente
        // Cada archivo dentro de configuraciones debe implementar IEntityTypeConfiguration<T> 
        // para que esta función los detecte y aplique las configuraciones correspondientes en todo los demás modelos.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}