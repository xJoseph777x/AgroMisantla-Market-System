namespace MarketSystemAPI.DTOs.Productos;

public class ActualizarProductoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public double Precio { get; set; }
    public int Existencias { get; set; }
    public int CategoriaId { get; set; }
    public string? Activo { get; set; }
    public List<CrearImagenRequest> Imagenes { get; set; } = new();
}