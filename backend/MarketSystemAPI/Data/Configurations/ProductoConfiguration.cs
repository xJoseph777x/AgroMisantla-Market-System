using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Producto");
        builder.HasKey(p => p.IdProducto);
        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(150);
    }
}