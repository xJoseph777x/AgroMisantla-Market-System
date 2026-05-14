using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobile;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Cliente");
        builder.HasKey(c => c.IdCliente);
        builder.Property(c => c.Activo).HasDefaultValue(true);

        // Cliente → Persona (1:1)
        builder.HasOne(c => c.Persona)
               .WithOne(p => p.Cliente)
               .HasForeignKey<Cliente>(c => c.IdPersona)  // ← AGREGAR ESTA LÍNEA
               .OnDelete(DeleteBehavior.Cascade);
    }
}