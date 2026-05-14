using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobiles;

public class TipoTelefonoConfiguration : IEntityTypeConfiguration<TipoTelefono>
{
    public void Configure(EntityTypeBuilder<TipoTelefono> builder)
    {
        builder.ToTable("TipoTelefono");
        builder.HasKey(t => t.IdTipoTelefono);
        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(30);
    }
}