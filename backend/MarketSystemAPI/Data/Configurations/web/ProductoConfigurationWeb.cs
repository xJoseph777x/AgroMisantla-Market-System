using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Data.Configurations.Web;

public class ProductoConfigurationWeb : IEntityTypeConfiguration<ProductoWeb>
{
    public void Configure(EntityTypeBuilder<ProductoWeb> builder)
    {
        builder.ToTable("Producto", "web");
        builder.HasKey(p => p.IdProducto);
        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Descripcion).HasMaxLength(500);
        builder.Property(p => p.Precio).HasColumnType("decimal(10,2)");
        // Columna en BD: fechaCreacion
        builder.Property(p => p.FechaPublicacion).HasColumnName("fechaCreacion").HasDefaultValueSql("GETDATE()");
        // disponible | agotado | descontinuado
        builder.Property(p => p.Activo).IsRequired().HasMaxLength(50).HasDefaultValue("disponible");
        // FK columnas en BD: vendedorId, categoriaId
        builder.Property(p => p.IdVendedor).HasColumnName("vendedorId");
        builder.Property(p => p.IdCategoria).HasColumnName("categoriaId");

        // Producto → Vendedor
        builder.HasOne(p => p.Vendedor)
               .WithMany()
               .HasForeignKey(p => p.IdVendedor)
               .OnDelete(DeleteBehavior.Cascade);

        // Producto → Categoria
        builder.HasOne(p => p.Categoria)
               .WithMany(c => c.Productos)
               .HasForeignKey(p => p.IdCategoria)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
