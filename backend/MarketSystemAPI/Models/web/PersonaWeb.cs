namespace MarketSystemAPI.Models.Web;

public class PersonaWeb
{
    public int IdPersona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int RolId { get; set; }
    public DateTime FechaCreacion { get; set; }

    // Navegacion
    public RolWeb? Rol { get; set; }
    public UsuarioWeb? Usuario { get; set; }
    public VendedorWeb? Vendedor { get; set; }
    public ClienteWeb? Cliente { get; set; }
}
