using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MarketSystemAPI.Extensions;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Mensajes;
using MarketSystemAPI.Models;
using MarketSystemAPI.Services;

namespace MarketSystemAPI.Hubs;

[Authorize]
public class MensajeHub : Hub
{
    private readonly MensajeService _mensajeService;
    private readonly AppDbContext _db;

    // Diccionario para mapear usuarioId con connectionId
    private static Dictionary<int, string> UsuariosConectados = new();

    public MensajeHub(MensajeService mensajeService, AppDbContext db)
    {
        _mensajeService = mensajeService;
        _db = db;
    }

    // Cuando un cliente se conecta
    public override async Task OnConnectedAsync()
    {
        // Esperar a que se registre el usuario
        await base.OnConnectedAsync();
    }

    // Registrar usuario conectado
    public async Task RegistrarUsuario(int usuarioId)
    {
        // Solo se puede registrar el propio usuario (según el JWT)
        if (usuarioId != Context.User!.GetUserId())
            throw new HubException("No autorizado");

        lock (UsuariosConectados)
        {
            if (UsuariosConectados.ContainsKey(usuarioId))
                UsuariosConectados[usuarioId] = Context.ConnectionId;
            else
                UsuariosConectados.Add(usuarioId, Context.ConnectionId);
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, $"usuario_{usuarioId}");
        await Clients.All.SendAsync("UsuarioEnLinea", usuarioId);
    }

    // Enviar mensaje en tiempo real
    public async Task EnviarMensaje(EnviarMensajeRequestDTO request)
    {
        if (request.RemitenteId != Context.User!.GetUserId())
            throw new HubException("No autorizado");

        // Usar el servicio existente para guardar en BD
        var (exito, mensaje, datos) = await _mensajeService.EnviarMensajeAsync(request);

        if (!exito)
        {
            await Clients.Caller.SendAsync("Error", mensaje);
            return;
        }

        // Enviar al destinatario en tiempo real si está conectado
        if (UsuariosConectados.TryGetValue(request.DestinatarioId, out var connectionId))
        {
            await Clients.Client(connectionId).SendAsync("RecibirMensaje", datos);
        }

        // Confirmar al remitente que se envió
        await Clients.Caller.SendAsync("MensajeEnviado", datos);
    }

    // Marcar mensaje como leído
    public async Task MarcarComoLeido(int mensajeId)
    {
        var (exito, mensaje) = await _mensajeService.MarcarComoleidoAsync(mensajeId);

        if (exito)
        {
            // Obtener el mensaje para saber quién es el remitente
            var msgBD = await _db.Mensajes.FindAsync(mensajeId);
            if (msgBD != null)
            {
                // Notificar al remitente que el mensaje fue leído
                if (UsuariosConectados.TryGetValue(msgBD.RemitenteId, out var connectionId))
                {
                    await Clients.Client(connectionId).SendAsync("MensajeLeido", mensajeId);
                }
            }
        }
    }

    // Cuando se desconecta
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Buscar y remover el usuario
        var usuarioId = UsuariosConectados.FirstOrDefault(x => x.Value == Context.ConnectionId).Key;
        if (usuarioId != 0)
        {
            lock (UsuariosConectados)
            {
                UsuariosConectados.Remove(usuarioId);
            }
            await Clients.All.SendAsync("UsuarioEnLinea", usuarioId); // Notificar que está offline
        }

        await base.OnDisconnectedAsync(exception);
    }
}