using MarketSystemAPI.Models;

namespace MarketSystemAPI.Models.Web;

// Direccion vinculada a una Persona (reemplaza campos en Vendedor/Cliente)
public class DireccionWeb
{
    public int IdDireccion { get; set; }
    public int IdPersona { get; set; }
    public string? Calle { get; set; }
    public string Municipio { get; set; } = string.Empty;
    public string? Ciudad { get; set; }
    public string? Estado { get; set; }
    public string? Referencia { get; set; }
    public bool Principal { get; set; }

    // Navegacion
    public Persona? Persona { get; set; }
}
