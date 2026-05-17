using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class PersonaConfiguration : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        // Tabla y clave primaria
        builder.ToTable("Persona");
        builder.HasKey(p => p.IdPersona);
        builder.Property(p => p.IdPersona).HasColumnName("idPersona");

        // Propiedades
        builder.Property(p => p.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.Apellido)
            .HasColumnName("apellido")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.RolId)
            .HasColumnName("rolId")
            .IsRequired();

        builder.Property(p => p.FechaCreacion)
            .HasColumnName("fechaCreacion")
            .IsRequired()
            .HasDefaultValueSql("CAST(GETDATE() AS DATE)");

        // Relación con Rol
        builder.HasOne(p => p.Rol)
            .WithMany(r => r.Personas)
            .HasForeignKey(p => p.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación con Usuario (1:1)
        builder.HasOne(p => p.Usuario)
            .WithOne(u => u.Persona)
            .HasForeignKey<Usuario>(u => u.IdPersona)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con Cliente (1:1)
        builder.HasOne(p => p.Cliente)
            .WithOne(c => c.Persona)
            .HasForeignKey<Cliente>(c => c.IdPersona)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con Vendedor (1:1)
        builder.HasOne(p => p.Vendedor)
            .WithOne(v => v.Persona)
            .HasForeignKey<Vendedor>(v => v.IdPersona)
            .OnDelete(DeleteBehavior.Cascade);

        // Constraint: nombre y apellido no vacíos
        builder.HasCheckConstraint("CK_Persona_Nombre", "LEN(nombre) > 0 AND LEN(apellido) > 0");
    }
}