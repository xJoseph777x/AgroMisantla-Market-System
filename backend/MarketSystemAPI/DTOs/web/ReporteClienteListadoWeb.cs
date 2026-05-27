namespace MarketSystemAPI.DTOs.Web;

public class ReporteClienteListadoWeb
{
    public int IdReporte { get; set; }
    public string ClienteReportado { get; set; } = string.Empty;
    public string ReportadoPor { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public DateTime FechaReporte { get; set; }
    public string Estado { get; set; } = string.Empty;
}