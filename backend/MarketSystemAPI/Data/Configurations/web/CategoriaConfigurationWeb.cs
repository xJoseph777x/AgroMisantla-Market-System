using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Data.Configurations.Web;

public class CategoriaConfigurationWeb : IEntityTypeConfiguration<CategoriaWeb>
{
    public void Configure(EntityTypeBuilder<CategoriaWeb> builder)
    {
        builder.ToTable("Categoria", "web");
        builder.HasKey(c => c.IdCategoria);
        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
        builder.HasIndex(c => c.Nombre).IsUnique();
        builder.Property(c => c.Descripcion).HasMaxLength(300);
        builder.Property(c => c.Activo).HasDefaultValue(true);
    }
}
