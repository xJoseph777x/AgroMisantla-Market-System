using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class TipoTelefonoConfiguration : IEntityTypeConfiguration<TipoTelefono>
{
    public void Configure(EntityTypeBuilder<TipoTelefono> builder)
    {
        // Tabla y clave primaria
        builder.ToTable("TipoTelefono");
        builder.HasKey(tt => tt.IdTipoTelefono);
        builder.Property(tt => tt.IdTipoTelefono).HasColumnName("idTipoTelefono");

        // Propiedades
        builder.Property(tt => tt.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(tt => tt.Nombre)
            .IsUnique();

        builder.Property(tt => tt.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(100);

        // Constraint: nombre no vacío
        builder.HasCheckConstraint("CK_TipoTelefono_Nombre", "LEN(nombre) > 0");
    }
}