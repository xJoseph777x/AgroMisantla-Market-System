using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class VendedorConfiguration : IEntityTypeConfiguration<Vendedor>
{
    public void Configure(EntityTypeBuilder<Vendedor> builder)
    {
        builder.ToTable("Vendedor");
        builder.HasKey(v => v.IdVendedor);
        builder.Property(v => v.Descripcion).HasMaxLength(500);
        builder.Ignore(v => v.Ubicacion); // columna no existe en la BD actual
        builder.Property(v => v.Verificado).HasDefaultValue(false);
    }
}
