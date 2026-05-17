// Models/ImagenMovil.cs
namespace MarketSystemAPI.Models;

public class Imagen
{
    public int IdImagen { get; set; }
    public int ProductId { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Principal { get; set; }

    public Producto? Producto { get; set; }
}