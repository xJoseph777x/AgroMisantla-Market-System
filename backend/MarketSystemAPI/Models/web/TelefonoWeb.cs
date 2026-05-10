using MarketSystemAPI.Models;

namespace MarketSystemAPI.Models.Web;

// Telefono vinculado a una Persona, con tipo de catalogo
public class TelefonoWeb
{
    public int IdTelefono { get; set; }
    public int IdPersona { get; set; }
    public string Numero { get; set; } = string.Empty;
    public int TipoId { get; set; }

    // Navegacion
    public Persona? Persona { get; set; }
    public TipoTelefonoWeb? TipoTelefono { get; set; }
}
