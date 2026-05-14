// Data/Configurations/Mobile/ProductoMovilConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobiles;

public class ProductoMovilConfiguration : IEntityTypeConfiguration<ProductoMovil>
{
    public void Configure(EntityTypeBuilder<ProductoMovil> builder)
    {
        builder.ToTable("Producto");
        builder.HasKey(p => p.IdProducto);
        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Descripcion).HasMaxLength(1000);
        builder.Property(p => p.Precio).HasPrecision(10, 2);
        builder.Property(p => p.Existencias).HasDefaultValue(0);
        builder.Property(p => p.Activo).HasDefaultValue("disponible").HasMaxLength(50);
        builder.Property(p => p.FechaCreacion).HasDefaultValueSql("CAST(GETDATE() AS DATE)");

        builder.HasOne(p => p.Vendedor)
               .WithMany()
               .HasForeignKey(p => p.VendedorId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Categoria)
               .WithMany(c => c.Productos)
               .HasForeignKey(p => p.CategoriaId);

        builder.HasMany(p => p.Imagenes)
               .WithOne(i => i.Producto)
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}