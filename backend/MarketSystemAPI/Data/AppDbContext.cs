using MarketSystemAPI.Data.Configurations;
using MarketSystemAPI.Data.Configurations.Web;
using MarketSystemAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketSystemAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ================================================================
    // TABLAS COMPARTIDAS — Una sola realidad para web y móvil
    // ================================================================
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Persona> Personas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Vendedor> Vendedores { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Imagen> Imagenes { get; set; }
    public DbSet<Telefono> Telefonos { get; set; }
    public DbSet<TipoTelefono> TiposTelefono { get; set; }
    public DbSet<Direccion> Direcciones { get; set; }
    public DbSet<Mensaje> Mensajes { get; set; }
    public DbSet<ReporteCliente> ReportesCliente { get; set; }

    // ================================================================
    // TABLAS SOLO WEB
    // ================================================================
    public DbSet<EstadoReporte> EstadosReporte { get; set; }
    public DbSet<ReporteVendedor> ReportesVendedor { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas las configuraciones de la carpeta Configurations/
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}