using MarketSystemAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static System.Net.Mime.MediaTypeNames;

namespace MarketSystemAPI.Data.Configurations;

public class ImagenConfiguration : IEntityTypeConfiguration<Imagen>
{
    public void Configure(EntityTypeBuilder<Imagen> builder)
    {
        // Tabla y clave primaria
        builder.ToTable("Imagen");
        builder.HasKey(i => i.IdImagen);
        builder.Property(i => i.IdImagen).HasColumnName("idImagen");

        // Propiedades
        builder.Property(i => i.ProductId)
            .HasColumnName("productId")
            .IsRequired();

        builder.Property(i => i.Url)
            .HasColumnName("url")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(i => i.Orden)
            .HasColumnName("orden")
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(i => i.Principal)
            .HasColumnName("principal")
            .IsRequired()
            .HasDefaultValue(false);

        // Relación con Producto (FK)
        builder.HasOne(i => i.Producto)
            .WithMany(p => p.Imagenes)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Constraint: orden > 0
        builder.HasCheckConstraint("CK_Imagen_Orden", "[orden] > 0");
    }
}