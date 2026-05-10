namespace MarketSystemAPI.Models.Web;

// Categoria de productos: Frutas, Vegetales, Granos, Lacteos...
public class CategoriaWeb
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }

    // Navegacion
    public ICollection<ProductoWeb> Productos { get; set; } = new List<ProductoWeb>();
}
