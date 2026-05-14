using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobile;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuario");
        builder.HasKey(u => u.IdUsuario);
        builder.Property(u => u.Correo).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Contrasena).IsRequired().HasMaxLength(255);
        builder.Property(u => u.Activo).HasDefaultValue(true);
        builder.HasIndex(u => u.Correo).IsUnique();

        // Usuario → Persona (1:1)
        builder.HasOne(u => u.Persona)
               .WithOne(p => p.Usuario)
               .HasForeignKey<Usuario>(u => u.IdPersona)  // ← AGREGAR ESTA LÍNEA
               .OnDelete(DeleteBehavior.Cascade);
    }
}