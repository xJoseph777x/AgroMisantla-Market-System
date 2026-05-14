// Data/Configurations/Mobile/CategoriaMovilConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobiles;

public class CategoriaMovilConfiguration : IEntityTypeConfiguration<CategoriaMovil>
{
    public void Configure(EntityTypeBuilder<CategoriaMovil> builder)
    {
        builder.ToTable("Categoria");
        builder.HasKey(c => c.IdCategoria);
        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Descripcion).HasMaxLength(500);
        builder.Property(c => c.Activo).HasDefaultValue(true);
        builder.HasIndex(c => c.Nombre).IsUnique();
    }
}