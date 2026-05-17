using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models;

namespace MarketSystemAPI.Data.Configurations;

public class MensajeConfiguration : IEntityTypeConfiguration<Mensaje>
{
    public void Configure(EntityTypeBuilder<Mensaje> builder)
    {
        // Tabla y clave primaria
        builder.ToTable("Mensaje");
        builder.HasKey(m => m.IdMensaje);
        builder.Property(m => m.IdMensaje).HasColumnName("idMensaje");

        // Propiedades
        builder.Property(m => m.RemitenteId)
            .HasColumnName("remitenteId")
            .IsRequired();

        builder.Property(m => m.DestinatarioId)
            .HasColumnName("destinatarioId")
            .IsRequired();

        builder.Property(m => m.Contenido)
            .HasColumnName("contenido")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(m => m.Leido)
            .HasColumnName("leido")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(m => m.FechaEnvio)
            .HasColumnName("fechaEnvio")
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        // Relación con Usuario (Remitente)
        builder.HasOne(m => m.Remitente)
            .WithMany(u => u.MensajesEnviados)
            .HasForeignKey(m => m.RemitenteId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con Usuario (Destinatario)
        builder.HasOne(m => m.Destinatario)
            .WithMany(u => u.MensajesRecibidos)
            .HasForeignKey(m => m.DestinatarioId)
            .OnDelete(DeleteBehavior.NoAction);

        // Constraint: remitenteId <> destinatarioId
        builder.HasCheckConstraint("CK_Mensaje_Usuarios", "[remitenteId] <> [destinatarioId]");
    }
}