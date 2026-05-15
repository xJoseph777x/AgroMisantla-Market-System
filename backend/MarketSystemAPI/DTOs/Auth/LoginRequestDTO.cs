namespace MarketSystemAPI.DTOs.Auth;

public class LoginRequestDTO
{
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}
//Eso si funciona