namespace MarketSystemAPI.DTOs.Web;

public class CambiarEstadoReporteWeb
{
    // pendiente | en_revision | resuelto | rechazado
    public string NuevoEstado { get; set; } = string.Empty;
}
