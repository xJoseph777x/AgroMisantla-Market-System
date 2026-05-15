namespace MarketSystemAPI.DTOs.Auth;

public class RegistroRequestDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}
//Guardado el que funciona 