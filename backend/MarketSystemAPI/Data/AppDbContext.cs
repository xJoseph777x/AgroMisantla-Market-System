using MarketSystemAPI.Data.Configurations.Mobile;
using MarketSystemAPI.Data.Configurations.Mobiles;
using MarketSystemAPI.Models;
using MarketSystemAPI.Models.Web;
using Microsoft.EntityFrameworkCore;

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

    // ================================================================
    // TABLAS MOBILE — Joseph
    // Registro y login de clientes desde la app
    // ================================================================
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Vendedor> Vendedores { get; set; }
    public DbSet<ProductoMovil> ProductosMovil { get; set; }
    public DbSet<CategoriaMovil> CategoriasMovil { get; set; }
    public DbSet<ImagenMovil> ImagenesMovil { get; set; }
    public DbSet<MensajeMovil> MensajesMovil { get; set; }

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
        // CONFIGURATIONS COMPARTIDAS
        // ================================================================
        modelBuilder.ApplyConfiguration(new RolConfiguration());
        modelBuilder.ApplyConfiguration(new PersonaConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new VendedorConfiguration());

        // ================================================================
        // CONFIGURATIONS MOBILE — Joseph
        // ================================================================
        modelBuilder.ApplyConfiguration(new ProductoMovilConfiguration());
        modelBuilder.ApplyConfiguration(new CategoriaMovilConfiguration());
        modelBuilder.ApplyConfiguration(new ImagenMovilConfiguration());
        modelBuilder.ApplyConfiguration(new MensajeMovilConfiguration());

        // ================================================================
        // empieza web
        // ================================================================
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly,
            t => t.Namespace == "MarketSystemAPI.Data.Configurations.Web"
        );
        // termina web

        base.OnModelCreating(modelBuilder);
    }
}
