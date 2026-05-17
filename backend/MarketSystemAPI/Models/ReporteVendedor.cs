using MarketSystemAPI.Models;

namespace MarketSystemAPI.Models;

public class ReporteVendedor
{
    public int IdReporte { get; set; }
    public int IdVendedorReportado { get; set; }
    public int IdUsuarioReportante { get; set; }
    public int IdEstado { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaReporte { get; set; }
    public DateTime? FechaResolucion { get; set; }

    public Vendedor? VendedorReportado { get; set; }
    public Usuario? UsuarioReportante { get; set; }
    public EstadoReporte? EstadoReporte { get; set; }
}
