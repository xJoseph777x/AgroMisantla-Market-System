namespace MarketSystemAPI.Models;

// Catalogo de estados de reporte: pendiente, en_revision, resuelto, rechazado
public class EstadoReporte
{
    public int IdEstadoReporte { get; set; }
    public string Nombre { get; set; } = string.Empty;

    // Navegacion
    public ICollection<ReporteVendedor> Reportes { get; set; } = new List<ReporteVendedor>();
}
