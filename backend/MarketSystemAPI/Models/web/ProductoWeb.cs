using MarketSystemAPI.Models;

namespace MarketSystemAPI.Models.Web;

// Producto publicado por un Vendedor bajo una Categoria
public class ProductoWeb
{
    public int IdProducto { get; set; }
    public int IdVendedor { get; set; }
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Existencias { get; set; }
    public DateTime FechaPublicacion { get; set; }
    // disponible | agotado | descontinuado
    public string Activo { get; set; } = "disponible";

    // Navegacion
    public Vendedor? Vendedor { get; set; }
    public CategoriaWeb? Categoria { get; set; }
}
