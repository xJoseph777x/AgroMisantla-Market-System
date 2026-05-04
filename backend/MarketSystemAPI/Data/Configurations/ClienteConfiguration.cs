using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Cliente");
        builder.HasKey(c => c.IdCliente);
        builder.Property(c => c.Direccion).HasMaxLength(200);
        builder.Property(c => c.Ciudad).HasMaxLength(100);
        builder.Property(c => c.Activo).HasDefaultValue(true);
    }
}