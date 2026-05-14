// Data/Configurations/Mobile/ImagenMovilConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobile;

public class ImagenMovilConfiguration : IEntityTypeConfiguration<ImagenMovil>
{
    public void Configure(EntityTypeBuilder<ImagenMovil> builder)
    {
        builder.ToTable("Imagen");
        builder.HasKey(i => i.IdImagen);
        builder.Property(i => i.Url).IsRequired().HasMaxLength(500);
        builder.Property(i => i.Orden).HasDefaultValue(1);
        builder.Property(i => i.Principal).HasDefaultValue(false);
    }
}