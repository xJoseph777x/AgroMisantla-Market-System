using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuario");
        builder.HasKey(u => u.IdUsuario);
        builder.Property(u => u.Correo).IsRequired().HasMaxLength(120);
        builder.HasIndex(u => u.Correo).IsUnique();
        builder.Property(u => u.Contrasena).IsRequired().HasMaxLength(255);
        builder.Property(u => u.Activo).HasDefaultValue(true);
    }
}