namespace MarketSystemAPI.DTOs.Productos;

public class CrearImagenRequest
{
    public string Url { get; set; } = string.Empty;
    public int Orden { get; set; }
    public bool Principal { get; set; }
}