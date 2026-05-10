using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Data.Configurations.Web;

public class EstadoReporteConfigurationWeb : IEntityTypeConfiguration<EstadoReporteWeb>
{
    public void Configure(EntityTypeBuilder<EstadoReporteWeb> builder)
    {
        builder.ToTable("EstadoReporte");
        // PK columna en BD: idEstado
        builder.HasKey(e => e.IdEstadoReporte);
        builder.Property(e => e.IdEstadoReporte).HasColumnName("idEstado");
        builder.Property(e => e.Nombre).IsRequired().HasMaxLength(50);
        builder.HasIndex(e => e.Nombre).IsUnique();
    }
}
