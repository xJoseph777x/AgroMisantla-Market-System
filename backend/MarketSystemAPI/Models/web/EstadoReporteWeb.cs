namespace MarketSystemAPI.Models.Web;

// Catalogo de estados de reporte: pendiente, en_revision, resuelto, rechazado
public class EstadoReporteWeb
{
    public int IdEstadoReporte { get; set; }
    public string Nombre { get; set; } = string.Empty;

    // Navegacion
    public ICollection<ReporteVendedorWeb> Reportes { get; set; } = new List<ReporteVendedorWeb>();
}
