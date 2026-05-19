import 'package:flutter/material.dart';
import '../services/chat_service.dart';
import '../models/chat_models.dart';
import 'dart:developer' as developer;

class ChatProvider extends ChangeNotifier {
  late ChatService chatService;

  List<Mensaje> mensajesActuales = [];
  List<Conversacion> conversaciones = [];
  List<Mensaje> mensajesNoLeidos = [];
  bool isLoading = false;
  bool isSending = false;
  String? errorMessage;
  int? _usuarioActualId;
  int? _conversacionActualId;

  ChatProvider({required String baseUrl, String? token}) {
    chatService = ChatService(baseUrl: baseUrl, token: token);
    _setupSignalRListeners();
  }

  Future<void> init(int usuarioId) async {
    print('🔌 Inicializando chat para usuario: $usuarioId');

    // Limpiar datos del usuario anterior (SIN notifyListeners aquí)
    print('🧹 Limpiando conversaciones anteriores...');
    conversaciones.clear();
    mensajesActuales.clear();
    mensajesNoLeidos.clear();
    _usuarioActualId = usuarioId;

    try {
      // Desconectar del anterior SignalR si estaba conectado
      if (chatService.isConnected) {
        print('🔌 Desconectando SignalR anterior...');
        chatService.desconectar();
        await Future.delayed(const Duration(milliseconds: 500));
      }

      // Conectar a SignalR con el nuevo usuario
      if (!chatService.isConnected) {
        print('🔌 Conectando a SignalR...');
        await chatService.conectarSignalR(usuarioId);
        print('✅ SignalR conectado');
      }

      // Cargar conversaciones y mensajes no leídos
      await loadConversaciones(usuarioId);
      await loadMensajesNoLeidos(usuarioId);

      // SOLO un notifyListeners al final
      notifyListeners();
    } catch (e) {
      print('❌ Error inicializando chat: $e');
      errorMessage = 'Error inicializando chat: $e';
      notifyListeners();
    }
  }
  // Configurar listeners de SignalR
  void _setupSignalRListeners() {
    chatService.signalRService.onMensajeRecibido = (mensaje) {
      final msg = Mensaje.fromJson(mensaje);
      developer.log('Mensaje recibido en listener: ${msg.contenido}');

      // Si estamos en una conversación específica, agregar el mensaje
      if (_conversacionActualId != null &&
          ((msg.remitenteId == _usuarioActualId && msg.destinatarioId == _conversacionActualId) ||
              (msg.destinatarioId == _usuarioActualId && msg.remitenteId == _conversacionActualId))) {
        mensajesActuales.add(msg);
        notifyListeners();
      }

      // Actualizar conversaciones si existe
      _actualizarConversacion(msg);
    };

    chatService.signalRService.onMensajeEnviado = (mensaje) {
      final msg = Mensaje.fromJson(mensaje);
      developer.log('Mensaje enviado confirmado: ${msg.idMensaje}');

      // Agregar a la conversación actual si estamos en ella
      if (_conversacionActualId != null &&
          msg.remitenteId == _usuarioActualId &&
          msg.destinatarioId == _conversacionActualId) {
        mensajesActuales.add(msg);
      }

      notifyListeners();
    };

    chatService.signalRService.onMensajeLeido = (mensajeId) {
      // Actualizar estado de lectura del mensaje
      final index = mensajesActuales.indexWhere((m) => m.idMensaje == mensajeId);
      if (index != -1) {
        developer.log('Mensaje $mensajeId marcado como leído');
      }
      notifyListeners();
    };

    chatService.signalRService.onError = (error) {
      errorMessage = error;
      developer.log('Error SignalR: $error', level: 1000);
      notifyListeners();
    };
  }

  // Actualizar conversación cuando llega un nuevo mensaje
  void _actualizarConversacion(Mensaje nuevoMensaje) {
    final index = conversaciones.indexWhere((c) =>
    c.otroUsuarioId == nuevoMensaje.remitenteId ||
        c.otroUsuarioId == nuevoMensaje.destinatarioId);

    if (index != -1) {
      // Actualizar conversación existente
      conversaciones[index] = Conversacion(
        otroUsuarioId: conversaciones[index].otroUsuarioId,
        otroUsuarioNombre: conversaciones[index].otroUsuarioNombre,
        otroUsuarioRol: conversaciones[index].otroUsuarioRol,
        ultimoMensaje: nuevoMensaje.contenido,
        ultimaFecha: nuevoMensaje.fechaEnvio,
        noLeidos: conversaciones[index].noLeidos +
            (nuevoMensaje.destinatarioId == _usuarioActualId && !nuevoMensaje.leido ? 1 : 0),
        mensajes: [...conversaciones[index].mensajes, nuevoMensaje],
      );

      // Mover a la parte superior
      final conv = conversaciones.removeAt(index);
      conversaciones.insert(0, conv);
    }

    notifyListeners();
  }

  // Cargar conversación con un usuario específico
  Future<void> loadConversacionCon(
      int usuarioActualId,
      int otroUsuarioId,
      String otroUsuarioNombre,
      ) async {
    _usuarioActualId = usuarioActualId;
    _conversacionActualId = otroUsuarioId;
    isLoading = true;
    errorMessage = null;
    notifyListeners();

    try {
      // Conectar a SignalR si no está conectado
      if (!chatService.isConnected) {
        await chatService.conectarSignalR(usuarioActualId);
      }

      // Cargar historial
      mensajesActuales = await chatService.obtenerConversacionCon(
        usuarioActualId,
        otroUsuarioId,
      );

      // Marcar como leídos los mensajes que recibimos
      for (var mensaje in mensajesActuales) {
        if (mensaje.destinatarioId == usuarioActualId && !mensaje.leido) {
          await marcarComoLeido(mensaje.idMensaje);
        }
      }

      isLoading = false;
      notifyListeners();
    } catch (e) {
      errorMessage = 'Error cargando conversación: $e';
      isLoading = false;
      notifyListeners();
    }
  }

  // Cargar todas las conversaciones
  Future<void> loadConversaciones(int usuarioId) async {
    isLoading = true;
    errorMessage = null;
    notifyListeners();

    try {
      if (!chatService.isConnected) {
        await chatService.conectarSignalR(usuarioId);
      }

      conversaciones = await chatService.obtenerConversaciones(usuarioId);
      isLoading = false;
      notifyListeners();
    } catch (e) {
      errorMessage = 'Error cargando conversaciones: $e';
      isLoading = false;
      notifyListeners();
    }
  }

  // Cargar mensajes no leídos
  Future<void> loadMensajesNoLeidos(int usuarioId) async {
    try {
      mensajesNoLeidos = await chatService.obtenerNoLeidos(usuarioId);
      notifyListeners();
    } catch (e) {
      developer.log('Error cargando no leídos: $e');
    }
  }

  // Enviar mensaje
  Future<bool> enviarMensaje(int remitenteId, int destinatarioId, String contenido) async {
    isSending = true;
    notifyListeners();

    try {
      await chatService.enviarMensajeSignalR(remitenteId, destinatarioId, contenido);
      isSending = false;
      notifyListeners();
      return true;
    } catch (e) {
      errorMessage = 'Error enviando mensaje: $e';
      isSending = false;
      notifyListeners();
      return false;
    }
  }

  // Marcar como leído
  Future<void> marcarComoLeido(int mensajeId) async {
    try {
      await chatService.marcarComoLeidoSignalR(mensajeId);
    } catch (e) {
      developer.log('Error marcando como leído: $e');
    }
  }

  // Limpiar conversación actual
  void clearConversacionActual() {
    mensajesActuales.clear();
    _conversacionActualId = null;
    notifyListeners();
  }



  @override
  void dispose() {
    chatService.desconectar();
    super.dispose();
  }
}