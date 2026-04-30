namespace MarketSystemAPI.Models;

public class Rol
{
    public int IdRol { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Permisos { get; set; } = string.Empty;
    public bool Activo { get; set; }

    // Navegación
    public ICollection<Persona> Personas { get; set; } = new List<Persona>();
}