using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations.Mobile;

public class MensajeMovilConfiguration : IEntityTypeConfiguration<MensajeMovil>
{
    public void Configure(EntityTypeBuilder<MensajeMovil> builder)
    {
        builder.ToTable("Mensaje");
        builder.HasKey(m => m.IdMensaje);
        builder.Property(m => m.Contenido).IsRequired().HasMaxLength(2000);
        builder.Property(m => m.FechaEnvio).HasDefaultValueSql("GETDATE()");
        builder.Property(m => m.Leido).HasDefaultValue(false);

        // Remitente
        builder.HasOne(m => m.Remitente)
               .WithMany()
               .HasForeignKey(m => m.RemitenteId)
               .OnDelete(DeleteBehavior.Cascade);

        // Destinatario
        builder.HasOne(m => m.Destinatario)
               .WithMany()
               .HasForeignKey(m => m.DestinatarioId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}