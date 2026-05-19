namespace MarketSystemAPI.DTOs.Productos;

public class CrearProductoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Existencias { get; set; }
    public int CategoriaId { get; set; }
    public List<CrearImagenDTO> Imagenes { get; set; } = new();
}

public class CrearImagenDTO
{
    public string Url { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Principal { get; set; }
}

public class ProductoCreadoDTO
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
}