namespace MarketSystemAPI.DTOs.Web;

public class ReporteDetalleWeb
{
    public int IdReporte { get; set; }
    public string AgricultorReportado { get; set; } = string.Empty;
    public int IdVendedorReportado { get; set; }
    public string ReportadoPor { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaReporte { get; set; }
    public DateTime? FechaResolucion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int IdEstado { get; set; }
}
