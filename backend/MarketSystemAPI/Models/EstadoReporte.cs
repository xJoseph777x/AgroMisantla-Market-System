namespace MarketSystemAPI.Models;

// Catalogo de estados de reporte: pendiente, en_revision, resuelto, rechazado
public class EstadoReporte
{
    public int IdEstado { get; set; }  // ← Así se llama en BD
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    // Navegacion
    public ICollection<ReporteVendedor> Reportes { get; set; } = new List<ReporteVendedor>();

    // Relación con ReporteCliente (nueva)
    public virtual ICollection<ReporteCliente>? ReportesCliente { get; set; }
}