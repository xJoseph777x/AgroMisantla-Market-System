using System.ComponentModel.DataAnnotations;

namespace MarketSystemAPI.Models;

public class Direccion
{
    public int IdDireccion { get; set; }

    public int IdPersona { get; set; }

    public string? Calle { get; set; }

    public string Municipio { get; set; } = string.Empty;

    public string? Ciudad { get; set; }

    public string? Estado { get; set; }

    public string? Referencia { get; set; }

    public bool Principal { get; set; }

    // Navegación
    public Persona Persona { get; set; } = null!;

}