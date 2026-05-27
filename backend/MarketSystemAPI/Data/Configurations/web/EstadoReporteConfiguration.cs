    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using MarketSystemAPI.Models;

    namespace MarketSystemAPI.Data.Configurations.Web;

    public class EstadoReporteConfiguration : IEntityTypeConfiguration<EstadoReporte>
    {
        public void Configure(EntityTypeBuilder<EstadoReporte> builder)
        {
            builder.ToTable("EstadoReporte");
            // PK columna en BD: idEstado
            builder.HasKey(e => e.IdEstado);
            builder.Property(e => e.IdEstado).HasColumnName("idEstado");
            builder.Property(e => e.Nombre).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.Nombre).IsUnique();
        }
    }
