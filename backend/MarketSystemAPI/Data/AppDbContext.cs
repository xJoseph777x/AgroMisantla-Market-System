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
        // ── PERSONA ──────────────────────────────────────────
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("Persona");
            entity.HasKey(p => p.IdPersona);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(p => p.FechaCreacion).HasDefaultValueSql("CAST(GETDATE() AS DATE)");

            // Persona → Rol
            entity.HasOne(p => p.Rol)
                  .WithMany(r => r.Personas)
                  .HasForeignKey(p => p.RolId);

            // Persona → Usuario (1:1)
            entity.HasOne(p => p.Usuario)
                  .WithOne(u => u.Persona)
                  .HasForeignKey<Usuario>(u => u.IdPersona);

            // Persona → Cliente (1:1)
            entity.HasOne(p => p.Cliente)
                  .WithOne(c => c.Persona)
                  .HasForeignKey<Cliente>(c => c.IdPersona);

            // Persona → Vendedor (1:1)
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
            entity.Property(c => c.Direccion).HasMaxLength(200);
            entity.Property(c => c.Ciudad).HasMaxLength(100);
            entity.Property(c => c.Activo).HasDefaultValue(true);
        });

        // ── VENDEDOR ─────────────────────────────────────────
        modelBuilder.Entity<Vendedor>(entity =>
        {
            entity.ToTable("Vendedor");
            entity.HasKey(v => v.IdVendedor);
            entity.Property(v => v.Descripcion).HasMaxLength(500);
            entity.Property(v => v.Ubicacion).HasMaxLength(200);
            entity.Property(v => v.Verificado).HasDefaultValue(false);
        });
    }
}