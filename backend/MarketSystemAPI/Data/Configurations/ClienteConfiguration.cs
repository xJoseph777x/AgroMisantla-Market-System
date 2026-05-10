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
        builder.Ignore(c => c.Direccion); // columna no existe en la BD actual
        builder.Ignore(c => c.Ciudad);    // columna no existe en la BD actual
        builder.Property(c => c.Activo).HasDefaultValue(true);
    }
}
