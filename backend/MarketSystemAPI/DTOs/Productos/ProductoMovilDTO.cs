namespace MarketSystemAPI.DTOs.Productos;

public class ProductoMovilDTO
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Existencias { get; set; }
    public string Activo { get; set; } = string.Empty;
    public string CategoriaNombre { get; set; } = string.Empty;
    public string VendedorNombre { get; set; } = string.Empty;
    public int VendedorId { get; set; }
    public List<ImagenMovilDTO> Imagenes { get; set; } = new();
}