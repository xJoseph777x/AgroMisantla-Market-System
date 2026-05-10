namespace MarketSystemAPI.Models.Web;

public class VendedorWeb
{
    public int IdVendedor { get; set; }
    public int IdPersona { get; set; }
    public string? Descripcion { get; set; }
    public bool Verificado { get; set; }

    // Navegacion
    public PersonaWeb? Persona { get; set; }
}
