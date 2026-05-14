// Models/MensajeMovil.cs
namespace MarketSystemAPI.Models;

public class MensajeMovil
{
    public int IdMensaje { get; set; }
    public int RemitenteId { get; set; }
    public int DestinatarioId { get; set; }
    public string Contenido { get; set; } = string.Empty;
    public bool Leido { get; set; }
    public DateTime FechaEnvio { get; set; }

    // Navegación
    public Usuario? Remitente { get; set; }
    public Usuario? Destinatario { get; set; }
}