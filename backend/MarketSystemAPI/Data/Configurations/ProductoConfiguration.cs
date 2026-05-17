using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        // Tabla y clave primaria
        builder.ToTable("Producto");
        builder.HasKey(p => p.IdProducto);
        builder.Property(p => p.IdProducto).HasColumnName("idProducto");

        // Propiedades
        builder.Property(p => p.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(1000);

        builder.Property(p => p.Precio)
            .HasColumnName("precio")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(p => p.Existencias)
            .HasColumnName("existencias")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(p => p.VendedorId)
            .HasColumnName("vendedorId")
            .IsRequired();

        builder.Property(p => p.CategoriaId)
            .HasColumnName("categoriaId")
            .IsRequired();

        builder.Property(p => p.Activo)
            .HasColumnName("activo")
            .HasMaxLength(50)
            .IsRequired()
            .HasDefaultValue("disponible");

        builder.Property(p => p.FechaCreacion)
            .HasColumnName("fechaCreacion")
            .IsRequired()
            .HasDefaultValueSql("CAST(GETDATE() AS DATE)");

        // Relación con Vendedor
        builder.HasOne(p => p.Vendedor)
            .WithMany(v => v.Productos)
            .HasForeignKey(p => p.VendedorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con Categoria
        builder.HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación con Imagenes (inversa ya configurada en ImagenConfiguration)
        builder.HasMany(p => p.Imagenes)
            .WithOne(i => i.Producto)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Constraints
        builder.HasCheckConstraint("CK_Producto_Precio", "[precio] > 0");
        builder.HasCheckConstraint("CK_Producto_Existencias", "[existencias] >= 0");
        builder.HasCheckConstraint("CK_Producto_Activo", "[activo] IN ('disponible', 'agotado', 'descontinuado')");
    }
}