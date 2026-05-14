namespace MarketSystemAPI.DTOs.Productos;

public class ImagenMovilDTO
{
    public int IdImagen { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Principal { get; set; }
}