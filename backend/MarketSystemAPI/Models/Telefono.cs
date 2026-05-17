using System.ComponentModel.DataAnnotations;

namespace MarketSystemAPI.Models;

public class Telefono
{
    public int IdTelefono { get; set; }

    public int IdPersona { get; set; }

    public string Numero { get; set; } = string.Empty;

    public int TipoId { get; set; }

    // Navegaciones
    public Persona Persona { get; set; } = null!;

    public TipoTelefono Tipo { get; set; } = null!;
}