using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Data.Configurations.Web;

public class DireccionConfigurationWeb : IEntityTypeConfiguration<DireccionWeb>
{
    public void Configure(EntityTypeBuilder<DireccionWeb> builder)
    {
        builder.ToTable("Direccion");
        builder.HasKey(d => d.IdDireccion);
        builder.Property(d => d.Municipio).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Calle).HasMaxLength(200);
        builder.Property(d => d.Ciudad).HasMaxLength(100);
        builder.Property(d => d.Estado).HasMaxLength(100);
        builder.Property(d => d.Referencia).HasMaxLength(200);
        builder.Property(d => d.Principal).HasDefaultValue(false);

        // Direccion → Persona
        builder.HasOne(d => d.Persona)
               .WithMany()
               .HasForeignKey(d => d.IdPersona)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
