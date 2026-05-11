using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Models;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ================================================================
    // TABLAS COMPARTIDAS — BASE DEL SISTEMA
    // No modificar sin avisar al equipo
    // Tablas existentes (Auth / App movil) — Joseph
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
    // empieza web
    // ================================================================
    public DbSet<TipoTelefonoWeb> TiposTelefono { get; set; }
    public DbSet<TelefonoWeb> Telefonos { get; set; }
    public DbSet<DireccionWeb> Direcciones { get; set; }
    public DbSet<CategoriaWeb> Categorias { get; set; }
    public DbSet<ProductoWeb> Productos { get; set; }
    public DbSet<EstadoReporteWeb> EstadosReporte { get; set; }
    public DbSet<ReporteVendedorWeb> ReportesVendedor { get; set; }
    // termina web

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ================================================================
        // empieza web
        // ================================================================
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly,
            t => t.Namespace == "MarketSystemAPI.Data.Configurations.Web"
        );
        // termina web

        // Aplica configuraciones moviles
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly,
            t => t.Namespace == "MarketSystemAPI.Data.Configurations"
        );

        base.OnModelCreating(modelBuilder);
    }
}
