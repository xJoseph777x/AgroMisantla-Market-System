namespace MarketSystemAPI.DTOs.Reportes;

public class CrearReporteDTO
{
    public int IdVendedorReportado { get; set; }
    public int IdUsuarioReportante { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public class ReporteCreadoDTO
{
    public int IdReporte { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}