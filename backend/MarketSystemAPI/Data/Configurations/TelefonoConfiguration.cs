using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class TelefonoConfiguration : IEntityTypeConfiguration<Telefono>
{
    public void Configure(EntityTypeBuilder<Telefono> builder)
    {
        // Tabla y clave primaria
        builder.ToTable("Telefono");
        builder.HasKey(t => t.IdTelefono);
        builder.Property(t => t.IdTelefono).HasColumnName("idTelefono");

        // Propiedades
        builder.Property(t => t.IdPersona)
            .HasColumnName("idPersona")
            .IsRequired();

        builder.Property(t => t.Numero)
            .HasColumnName("numero")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.TipoId)
            .HasColumnName("tipoId")
            .IsRequired();

        // Relación con Persona
        builder.HasOne(t => t.Persona)
            .WithMany(p => p.Telefonos)
            .HasForeignKey(t => t.IdPersona)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con TipoTelefono
        builder.HasOne(t => t.Tipo)
            .WithMany(tt => tt.Telefonos)
            .HasForeignKey(t => t.TipoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}