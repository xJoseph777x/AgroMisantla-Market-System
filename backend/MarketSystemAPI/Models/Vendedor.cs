namespace MarketSystemAPI.Models;

public class Vendedor
{
    public int IdVendedor { get; set; }
    public int IdPersona { get; set; }
    public string? Descripcion { get; set; }
    public string? Ubicacion { get; set; }
    public bool Verificado { get; set; }

    // Navegación
    public Persona? Persona { get; set; }
}
