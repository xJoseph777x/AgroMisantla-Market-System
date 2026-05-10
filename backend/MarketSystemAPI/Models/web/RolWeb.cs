namespace MarketSystemAPI.Models.Web;

public class RolWeb
{
    public int IdRol { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Permisos { get; set; } = string.Empty;
    public bool Activo { get; set; }

    // Navegacion
    public ICollection<PersonaWeb> Personas { get; set; } = new List<PersonaWeb>();
}
