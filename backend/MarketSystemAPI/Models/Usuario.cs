namespace MarketSystemAPI.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public int IdPersona { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public bool Activo { get; set; }

    // Navegación
    public Persona? Persona { get; set; }
    public List<Mensaje> MensajesEnviados { get; set; } = new();
    public List<Mensaje> MensajesRecibidos { get; set; } = new();
}