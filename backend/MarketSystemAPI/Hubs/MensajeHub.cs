using Microsoft.AspNetCore.SignalR;
using MarketSystemAPI.DTOs.Mensajes;
using MarketSystemAPI.Services;

namespace MarketSystemAPI.Hubs;

public class MensajeHub : Hub
{
    private readonly MensajeService _mensajeService;

    public MensajeHub(MensajeService mensajeService)
    {
        _mensajeService = mensajeService;
    }

    // Cliente se conecta al Hub
    public override async Task OnConnectedAsync()
    {
        var usuarioId = Context.User?.FindFirst("sub")?.Value ?? Context.ConnectionId;
        await Groups.AddToGroupAsync(Context.ConnectionId, $"usuario_{usuarioId}");
        await base.OnConnectedAsync();
    }

    // Enviar mensaje en tiempo real
    public async Task EnviarMensaje(int remitenteId, int destinatarioId, string contenido)
    {
        try
        {
            var request = new EnviarMensajeRequestDTO
            {
                RemitenteId = remitenteId,
                DestinatarioId = destinatarioId,
                Contenido = contenido
            };

            var (exito, mensaje, datos) = await _mensajeService.EnviarMensajeAsync(request);

            if (exito)
            {
                // Notificar al destinatario
                await Clients.Group($"usuario_{destinatarioId}")
                    .SendAsync("RecebirMensaje", datos);

                // Confirmar al remitente
                await Clients.Caller
                    .SendAsync("MensajeEnviado", datos);
            }
            else
            {
                await Clients.Caller.SendAsync("Error", mensaje);
            }
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", $"Error: {ex.Message}");
        }
    }

    // Marcar mensaje como leído
    public async Task MarcarComoLeido(int mensajeId, int remitenteId)
    {
        try
        {
            var (exito, mensaje) = await _mensajeService.MarcarComoleidoAsync(mensajeId);

            if (exito)
            {
                // Notificar al remitente que fue leído
                await Clients.Group($"usuario_{remitenteId}")
                    .SendAsync("MensajeLeido", mensajeId);
            }
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", $"Error: {ex.Message}");
        }
    }
}