namespace MarketSystemAPI.Models;

public class Vendedor
{
    public int IdVendedor { get; set; }
    public int IdPersona { get; set; }
    public string? Descripcion { get; set; }
    public bool Verificado { get; set; }

    // Navegación
    public Persona? Persona { get; set; }
    public ICollection<ProductoMovil> Productos { get; set; } = new List<ProductoMovil>();
}