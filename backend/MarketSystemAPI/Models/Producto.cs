using System.ComponentModel.DataAnnotations;

namespace MarketSystemAPI.Models;

public class Producto
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Existencias { get; set; }
    public int VendedorId { get; set; }
    public int CategoriaId { get; set; }
    public string Activo { get; set; } = "disponible";
    public DateTime FechaCreacion { get; set; }
    // Navegaciones
    public Vendedor Vendedor { get; set; } = null!;
    public Categoria Categoria { get; set; } = null!;
    public List<Imagen> Imagenes { get; set; } = new();
}