namespace MarketSystemAPI.Models.Web;

public class ClienteWeb
{
    public int IdCliente { get; set; }
    public int IdPersona { get; set; }
    public bool Activo { get; set; }

    // Navegacion
    public PersonaWeb? Persona { get; set; }
}
