// Modelo para enviar un mensaje
class EnviarMensajeRequest {
  final int remitenteId;
  final int destinatarioId;
  final String contenido;

  EnviarMensajeRequest({
    required this.remitenteId,
    required this.destinatarioId,
    required this.contenido,
  });

  Map<String, dynamic> toJson() => {
    'remitenteId': remitenteId,
    'destinatarioId': destinatarioId,
    'contenido': contenido,
  };
}

// Modelo para marcar mensaje como leido
class MarcarLeidoRequest {
  final int mensajeId;

  MarcarLeidoRequest({
    required this.mensajeId,
  });

  Map<String, dynamic> toJson() => {
    'mensajeId': mensajeId,
  };
}

// Modelo de mensaje individual
class Mensaje {
  final int idMensaje;
  final int remitenteId;
  final String remitenteNombre;
  final int remitenteRol;
  final int destinatarioId;
  final String destinatarioNombre;
  final int destinatarioRol;
  final String contenido;
  final bool leido;
  final DateTime fechaEnvio;

  Mensaje({
    required this.idMensaje,
    required this.remitenteId,
    required this.remitenteNombre,
    required this.remitenteRol,
    required this.destinatarioId,
    required this.destinatarioNombre,
    required this.destinatarioRol,
    required this.contenido,
    required this.leido,
    required this.fechaEnvio,
  });

  factory Mensaje.fromJson(Map<String, dynamic> json) {
    return Mensaje(
      idMensaje: json['idMensaje'] ?? 0,
      remitenteId: json['remitenteId'] ?? 0,
      remitenteNombre: json['remitenteNombre'] ?? '',
      remitenteRol: json['remitenteRol'] ?? 0,
      destinatarioId: json['destinatarioId'] ?? 0,
      destinatarioNombre: json['destinatarioNombre'] ?? '',
      destinatarioRol: json['destinatarioRol'] ?? 0,
      contenido: json['contenido'] ?? '',
      leido: json['leido'] ?? false,
      fechaEnvio: DateTime.parse(json['fechaEnvio'] ?? DateTime.now().toIso8601String()),
    );
  }

  // Verificar si el mensaje fue enviado por el usuario actual
  bool isSentBy(int usuarioId) => remitenteId == usuarioId;

  // Verificar si el mensaje fue recibido por el usuario actual
  bool isReceivedBy(int usuarioId) => destinatarioId == usuarioId;

  // Formatear la fecha para mostrar
  String get formattedTime {
    final now = DateTime.now();
    final difference = now.difference(fechaEnvio);

    if (difference.inDays > 7) {
      return '${fechaEnvio.day}/${fechaEnvio.month}/${fechaEnvio.year}';
    } else if (difference.inDays > 0) {
      return 'hace ${difference.inDays} d';
    } else if (difference.inHours > 0) {
      return 'hace ${difference.inHours} h';
    } else if (difference.inMinutes > 0) {
      return 'hace ${difference.inMinutes} min';
    } else {
      return 'ahora';
    }
  }

  // Obtener hora exacta
  String get exactTime {
    return '${fechaEnvio.hour.toString().padLeft(2, '0')}:${fechaEnvio.minute.toString().padLeft(2, '0')}';
  }
}

// Modelo de conversación (agrupación de mensajes)
class Conversacion {
  final int otroUsuarioId;
  final String otroUsuarioNombre;
  final int otroUsuarioRol;
  final String ultimoMensaje;
  final DateTime ultimaFecha;
  final int noLeidos;
  final List<Mensaje> mensajes;

  Conversacion({
    required this.otroUsuarioId,
    required this.otroUsuarioNombre,
    required this.otroUsuarioRol,
    required this.ultimoMensaje,
    required this.ultimaFecha,
    required this.noLeidos,
    this.mensajes = const [],
  });

  // Crear conversación a partir de una lista de mensajes
  factory Conversacion.fromMensajes(int usuarioActualId, List<Mensaje> mensajes) {
    if (mensajes.isEmpty) {
      throw Exception('No hay mensajes para crear conversación');
    }

    // Determinar con quién está conversando
    final primerMensaje = mensajes.first;
    final otroUsuarioId = primerMensaje.remitenteId == usuarioActualId
        ? primerMensaje.destinatarioId
        : primerMensaje.remitenteId;

    final otroUsuarioNombre = primerMensaje.remitenteId == usuarioActualId
        ? primerMensaje.destinatarioNombre
        : primerMensaje.remitenteNombre;

    final otroUsuarioRol = primerMensaje.remitenteId == usuarioActualId
        ? primerMensaje.destinatarioRol
        : primerMensaje.remitenteRol;

    // Obtener último mensaje
    final ultimo = mensajes.last;

    // Contar mensajes no leídos donde el usuario actual es el destinatario
    final noLeidos = mensajes.where((m) =>
    m.destinatarioId == usuarioActualId && !m.leido).length;

    return Conversacion(
      otroUsuarioId: otroUsuarioId,
      otroUsuarioNombre: otroUsuarioNombre,
      otroUsuarioRol: otroUsuarioRol,
      ultimoMensaje: ultimo.contenido,
      ultimaFecha: ultimo.fechaEnvio,
      noLeidos: noLeidos,
      mensajes: mensajes,
    );
  }

  // Formatear fecha de última actividad
  String get formattedLastTime {
    final now = DateTime.now();
    final difference = now.difference(ultimaFecha);

    if (difference.inDays > 7) {
      return '${ultimaFecha.day}/${ultimaFecha.month}';
    } else if (difference.inDays > 0) {
      return 'hace ${difference.inDays} d';
    } else if (difference.inHours > 0) {
      return 'hace ${difference.inHours} h';
    } else if (difference.inMinutes > 0) {
      return 'hace ${difference.inMinutes} min';
    } else {
      return 'ahora';
    }
  }
}

// Estado de conexión de SignalR
enum SignalRConnectionStatus {
  disconnected,
  connecting,
  connected,
  error,
}