using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobile;

public class VendedorConfiguration : IEntityTypeConfiguration<Vendedor>
{
    public void Configure(EntityTypeBuilder<Vendedor> builder)
    {
        builder.ToTable("Vendedor");
        builder.HasKey(v => v.IdVendedor);
        builder.Property(v => v.Descripcion).HasMaxLength(500);
        builder.Property(v => v.Verificado).HasDefaultValue(false);

        builder.HasOne(v => v.Persona)
               .WithOne(p => p.Vendedor)
               .HasForeignKey<Vendedor>(v => v.IdPersona)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.Productos)
               .WithOne(p => p.Vendedor)
               .HasForeignKey(p => p.VendedorId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}