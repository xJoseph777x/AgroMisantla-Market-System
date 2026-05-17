using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class DireccionConfiguration : IEntityTypeConfiguration<Direccion>
{
    public void Configure(EntityTypeBuilder<Direccion> builder)
    {
        // Tabla y clave primaria
        builder.ToTable("Direccion");
        builder.HasKey(d => d.IdDireccion);
        builder.Property(d => d.IdDireccion).HasColumnName("idDireccion");

        // Propiedades
        builder.Property(d => d.IdPersona)
            .HasColumnName("idPersona")
            .IsRequired();

        builder.Property(d => d.Calle)
            .HasColumnName("calle")
            .HasMaxLength(200);

        builder.Property(d => d.Municipio)
            .HasColumnName("municipio")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(d => d.Ciudad)
            .HasColumnName("ciudad")
            .HasMaxLength(100);

        builder.Property(d => d.Estado)
            .HasColumnName("estado")
            .HasMaxLength(100);

        builder.Property(d => d.Referencia)
            .HasColumnName("referencia")
            .HasMaxLength(200);

        builder.Property(d => d.Principal)
            .HasColumnName("principal")
            .IsRequired()
            .HasDefaultValue(false);

        // Relación con Persona (FK)
        builder.HasOne(d => d.Persona)
            .WithMany(p => p.Direcciones)
            .HasForeignKey(d => d.IdPersona)
            .OnDelete(DeleteBehavior.Cascade);
    }
}