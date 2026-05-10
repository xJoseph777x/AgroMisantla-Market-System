using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Models;
using MarketSystemAPI.Models.Web;
using MarketSystemAPI.Data.Configurations.Web;

namespace MarketSystemAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ================================================================
    // Tablas existentes (Auth / App movil)
    // ================================================================
    public DbSet<Persona> Personas { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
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
    // ================================================================
    // termina web
    // ================================================================

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── PERSONA ──────────────────────────────────────────
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("Persona");
            entity.HasKey(p => p.IdPersona);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(p => p.FechaCreacion).HasDefaultValueSql("CAST(GETDATE() AS DATE)");

            entity.HasOne(p => p.Rol)
                  .WithMany(r => r.Personas)
                  .HasForeignKey(p => p.RolId);

            entity.HasOne(p => p.Usuario)
                  .WithOne(u => u.Persona)
                  .HasForeignKey<Usuario>(u => u.IdPersona);

            entity.HasOne(p => p.Cliente)
                  .WithOne(c => c.Persona)
                  .HasForeignKey<Cliente>(c => c.IdPersona);

            entity.HasOne(p => p.Vendedor)
                  .WithOne(v => v.Persona)
                  .HasForeignKey<Vendedor>(v => v.IdPersona);
        });

        // ── ROL ──────────────────────────────────────────────
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.ToTable("Rol");
            entity.HasKey(r => r.IdRol);
            entity.Property(r => r.Nombre).IsRequired().HasMaxLength(50);
            entity.Property(r => r.Permisos).IsRequired();
            entity.Property(r => r.Activo).HasDefaultValue(true);
        });

        // ── USUARIO ──────────────────────────────────────────
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(u => u.IdUsuario);
            entity.Property(u => u.Correo).IsRequired().HasMaxLength(120);
            entity.HasIndex(u => u.Correo).IsUnique();
            entity.Property(u => u.Contrasena).IsRequired().HasMaxLength(255);
            entity.Property(u => u.Activo).HasDefaultValue(true);
        });

        // ── CLIENTE ──────────────────────────────────────────
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Cliente");
            entity.HasKey(c => c.IdCliente);
            entity.Property(c => c.Activo).HasDefaultValue(true);
        });

        // ── VENDEDOR ─────────────────────────────────────────
        modelBuilder.Entity<Vendedor>(entity =>
        {
            entity.ToTable("Vendedor");
            entity.HasKey(v => v.IdVendedor);
            entity.Property(v => v.Descripcion).HasMaxLength(500);
            entity.Property(v => v.Verificado).HasDefaultValue(false);
        });

        // ================================================================
        // empieza web
        // ================================================================
        modelBuilder.ApplyConfiguration(new TipoTelefonoConfigurationWeb());
        modelBuilder.ApplyConfiguration(new TelefonoConfigurationWeb());
        modelBuilder.ApplyConfiguration(new DireccionConfigurationWeb());
        modelBuilder.ApplyConfiguration(new CategoriaConfigurationWeb());
        modelBuilder.ApplyConfiguration(new ProductoConfigurationWeb());
        modelBuilder.ApplyConfiguration(new EstadoReporteConfigurationWeb());
        modelBuilder.ApplyConfiguration(new ReporteVendedorConfigurationWeb());
        // ================================================================
        // termina web
        // ================================================================
    }
}
