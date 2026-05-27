    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using MarketSystemAPI.Models;

    namespace MarketSystemAPI.Data.Configurations.Web;

    public class ReporteVendedorConfiguration : IEntityTypeConfiguration<ReporteVendedor>
    {
        public void Configure(EntityTypeBuilder<ReporteVendedor> builder)
        {
            builder.ToTable("ReporteVendedor");
            builder.HasKey(r => r.IdReporte);
            builder.Property(r => r.Motivo).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Descripcion).HasMaxLength(1000);
            builder.Property(r => r.FechaReporte).HasDefaultValueSql("GETDATE()");
            // FK columnas en BD: vendedorId, reportadoPorId, estadoId
            builder.Property(r => r.IdVendedorReportado).HasColumnName("vendedorId");
            builder.Property(r => r.IdUsuarioReportante).HasColumnName("reportadoPorId");
            builder.Property(r => r.IdEstado).HasColumnName("estadoId");

            // ReporteVendedor → Vendedor (el reportado)
            builder.HasOne(r => r.VendedorReportado)
                   .WithMany()
                   .HasForeignKey(r => r.IdVendedorReportado)
                   .OnDelete(DeleteBehavior.Restrict);

            // ReporteVendedor → Usuario (quien reporta)
            builder.HasOne(r => r.UsuarioReportante)
                   .WithMany()
                   .HasForeignKey(r => r.IdUsuarioReportante)
                   .OnDelete(DeleteBehavior.Restrict);

            // ReporteVendedor → EstadoReporte
            builder.HasOne(r => r.EstadoReporte)
                   .WithMany(e => e.Reportes)
                   .HasForeignKey(r => r.IdEstado)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
