namespace MarketSystemAPI.Models;

public class Persona
{
    public int IdPersona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int RolId { get; set; }
    public DateTime FechaCreacion { get; set; }

    // Navegación
    public Rol? Rol { get; set; }
    public Usuario? Usuario { get; set; }
    public Cliente? Cliente { get; set; }
    public Vendedor? Vendedor { get; set; }
    public List<Telefono> Telefonos { get; set; } = new();
    public List<Direccion> Direcciones { get; set; } = new();
}