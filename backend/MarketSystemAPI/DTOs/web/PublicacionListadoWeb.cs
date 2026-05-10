namespace MarketSystemAPI.DTOs.Web;

public class PublicacionListadoWeb
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Agricultor { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Existencias { get; set; }
    public DateTime FechaPublicacion { get; set; }
    // disponible | agotado | descontinuado
    public string Estado { get; set; } = string.Empty;
}
