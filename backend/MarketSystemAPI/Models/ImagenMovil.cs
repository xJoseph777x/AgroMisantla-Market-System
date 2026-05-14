// Models/ImagenMovil.cs
namespace MarketSystemAPI.Models;

public class ImagenMovil
{
    public int IdImagen { get; set; }
    public int ProductId { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Principal { get; set; }

    public ProductoMovil? Producto { get; set; }
}