// Models/ProductoMovil.cs
namespace MarketSystemAPI.Models;

public class ProductoMovil
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Existencias { get; set; }
    public string Activo { get; set; } = "disponible";
    public int VendedorId { get; set; }
    public int CategoriaId { get; set; }
    public DateTime FechaCreacion { get; set; }

    public Vendedor? Vendedor { get; set; }
    public CategoriaMovil? Categoria { get; set; }
    public ICollection<ImagenMovil> Imagenes { get; set; } = new List<ImagenMovil>();
}