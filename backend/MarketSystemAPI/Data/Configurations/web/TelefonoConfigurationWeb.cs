using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Data.Configurations.Web;

public class TelefonoConfigurationWeb : IEntityTypeConfiguration<TelefonoWeb>
{
    public void Configure(EntityTypeBuilder<TelefonoWeb> builder)
    {
        builder.ToTable("Telefono");
        builder.HasKey(t => t.IdTelefono);
        builder.Property(t => t.Numero).IsRequired().HasMaxLength(20);

        // Telefono → Persona
        builder.HasOne(t => t.Persona)
               .WithMany()
               .HasForeignKey(t => t.IdPersona)
               .OnDelete(DeleteBehavior.Cascade);

        // Telefono → TipoTelefono
        builder.HasOne(t => t.TipoTelefono)
               .WithMany(tt => tt.Telefonos)
               .HasForeignKey(t => t.TipoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
