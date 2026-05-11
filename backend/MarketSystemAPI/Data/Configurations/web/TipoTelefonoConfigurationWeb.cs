using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Data.Configurations.Web;

public class TipoTelefonoConfigurationWeb : IEntityTypeConfiguration<TipoTelefonoWeb>
{
    public void Configure(EntityTypeBuilder<TipoTelefonoWeb> builder)
    {
        builder.ToTable("TipoTelefono");
        builder.HasKey(t => t.IdTipoTelefono);
        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(30);
        builder.HasIndex(t => t.Nombre).IsUnique();
        builder.Property(t => t.Descripcion).HasMaxLength(100);
    }
}
