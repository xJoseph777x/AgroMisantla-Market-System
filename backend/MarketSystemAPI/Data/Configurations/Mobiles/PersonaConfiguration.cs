using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobile;

public class PersonaConfiguration : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        builder.ToTable("Persona");
        builder.HasKey(p => p.IdPersona);
        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Apellido).IsRequired().HasMaxLength(100);
        builder.Property(p => p.FechaCreacion).HasDefaultValueSql("CAST(GETDATE() AS DATE)");

        // Persona → Rol
        builder.HasOne(p => p.Rol)
               .WithMany(r => r.Personas)
               .HasForeignKey(p => p.RolId);

        // Persona → Usuario (1:1)
        builder.HasOne(p => p.Usuario)
               .WithOne(u => u.Persona)
               .HasForeignKey<Usuario>(u => u.IdPersona)
               .OnDelete(DeleteBehavior.Cascade);

        // Persona → Cliente (1:1)
        builder.HasOne(p => p.Cliente)
               .WithOne(c => c.Persona)
               .HasForeignKey<Cliente>(c => c.IdPersona)
               .OnDelete(DeleteBehavior.Cascade);

        // Persona → Vendedor (1:1)
        builder.HasOne(p => p.Vendedor)
               .WithOne(v => v.Persona)
               .HasForeignKey<Vendedor>(v => v.IdPersona)
               .OnDelete(DeleteBehavior.Cascade);
    }
}