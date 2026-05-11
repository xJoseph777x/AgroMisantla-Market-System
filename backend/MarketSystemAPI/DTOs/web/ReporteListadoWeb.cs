namespace MarketSystemAPI.DTOs.Web;

public class ReporteListadoWeb
{
    public int IdReporte { get; set; }
    public string AgricultorReportado { get; set; } = string.Empty;
    public string ReportadoPor { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public DateTime FechaReporte { get; set; }
    // pendiente | en_revision | resuelto | rechazado
    public string Estado { get; set; } = string.Empty;
}
