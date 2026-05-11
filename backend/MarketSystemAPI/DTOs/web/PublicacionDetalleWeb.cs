namespace MarketSystemAPI.DTOs.Web;

public class PublicacionDetalleWeb
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Agricultor { get; set; } = string.Empty;
    public int IdVendedor { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public int IdCategoria { get; set; }
    public decimal Precio { get; set; }
    public int Existencias { get; set; }
    public DateTime FechaPublicacion { get; set; }
    public string Estado { get; set; } = string.Empty;
}
