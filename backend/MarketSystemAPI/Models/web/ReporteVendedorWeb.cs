using MarketSystemAPI.Models;

namespace MarketSystemAPI.Models.Web;

// Reporte de un cliente contra un agricultor/vendedor
public class ReporteVendedorWeb
{
    public int IdReporte { get; set; }
    public int IdVendedorReportado { get; set; }
    public int IdUsuarioReportante { get; set; }
    public int IdEstado { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaReporte { get; set; }
    public DateTime? FechaResolucion { get; set; }

    // Navegacion
    public Vendedor? VendedorReportado { get; set; }
    public Usuario? UsuarioReportante { get; set; }
    public EstadoReporteWeb? EstadoReporte { get; set; }
}
