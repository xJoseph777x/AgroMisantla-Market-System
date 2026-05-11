namespace MarketSystemAPI.Models.Web;

public class UsuarioWeb
{
    public int IdUsuario { get; set; }
    public int IdPersona { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public bool Activo { get; set; }

    // Navegacion
    public PersonaWeb? Persona { get; set; }
}
