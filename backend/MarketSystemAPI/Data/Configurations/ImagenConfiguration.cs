using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class ImagenConfiguration : IEntityTypeConfiguration<Imagen>
{
    public void Configure(EntityTypeBuilder<Imagen> builder)
    {
        builder.ToTable("Imagen");
        builder.HasKey(i => i.IdImagen);
    }
}