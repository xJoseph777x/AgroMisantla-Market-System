namespace MarketSystemAPI.DTOs.Web;

public class CambiarEstadoPublicacionWeb
{
    // disponible | agotado | descontinuado
    public string NuevoEstado { get; set; } = string.Empty;
}
