namespace MarketSystemAPI.Models;

public class Cliente
{
    public int IdCliente { get; set; }
    public int IdPersona { get; set; }
    public string? Direccion { get; set; }
    public string? Ciudad { get; set; }
    public bool Activo { get; set; }

    // Navegación
    public Persona? Persona { get; set; }
}
