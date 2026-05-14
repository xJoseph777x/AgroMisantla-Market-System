using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobile;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Rol");
        builder.HasKey(r => r.IdRol);
        builder.Property(r => r.Nombre).IsRequired().HasMaxLength(50);
        builder.Property(r => r.Permisos).IsRequired();
        builder.Property(r => r.Activo).HasDefaultValue(true);
        builder.HasIndex(r => r.Nombre).IsUnique();
    }
}