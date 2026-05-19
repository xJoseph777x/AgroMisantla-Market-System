import 'package:signalr_netcore/signalr_client.dart';
import 'dart:developer' as developer;

class SignalRService {
  late HubConnection _hubConnection;
  final String baseUrl;
  int? _usuarioId;
  bool _isConnected = false;

  // Callbacks para eventos
  Function(Map<String, dynamic>)? onMensajeRecibido;
  Function(Map<String, dynamic>)? onMensajeEnviado;
  Function(int)? onMensajeLeido;
  Function(int)? onUsuarioEnLinea;
  Function(String)? onError;

  SignalRService({required this.baseUrl});

  bool get isConnected => _isConnected;

  Future<void> conectar(int usuarioId) async {
    _usuarioId = usuarioId;

    try {
      print('🔌 Intentando conectar a: $baseUrl/hub/mensajes');
      print('🔌 Usuario ID: $usuarioId');

      _hubConnection = HubConnectionBuilder()
          .withUrl('$baseUrl/hub/mensajes')
          .withAutomaticReconnect()
          .build();

      print('✅ HubConnection creada');

      // Escuchar eventos del servidor
      _hubConnection.on('RecibirMensaje', (List<dynamic>? arguments) {
        print('📨 RecibirMensaje evento recibido');
        if (arguments != null && arguments.isNotEmpty) {
          try {
            final mensaje = arguments[0] as Map<String, dynamic>;
            print('📨 Mensaje recibido: ${mensaje['contenido']}');
            onMensajeRecibido?.call(mensaje);
            developer.log('Mensaje recibido: ${mensaje['contenido']}');
          } catch (e) {
            print('❌ Error procesando RecibirMensaje: $e');
          }
        }
      });

      _hubConnection.on('MensajeEnviado', (List<dynamic>? arguments) {
        print('✉️ MensajeEnviado evento recibido');
        if (arguments != null && arguments.isNotEmpty) {
          try {
            final mensaje = arguments[0] as Map<String, dynamic>;
            print('✉️ Mensaje confirmado: ${mensaje['idMensaje']}');
            onMensajeEnviado?.call(mensaje);
            developer.log('Mensaje confirmado: ${mensaje['idMensaje']}');
          } catch (e) {
            print('❌ Error procesando MensajeEnviado: $e');
          }
        }
      });

      _hubConnection.on('MensajeLeido', (List<dynamic>? arguments) {
        print('👁️ MensajeLeido evento recibido');
        if (arguments != null && arguments.isNotEmpty) {
          try {
            final mensajeId = arguments[0] as int;
            print('👁️ Mensaje leído: $mensajeId');
            onMensajeLeido?.call(mensajeId);
            developer.log('Mensaje leído: $mensajeId');
          } catch (e) {
            print('❌ Error procesando MensajeLeido: $e');
          }
        }
      });

      _hubConnection.on('UsuarioEnLinea', (List<dynamic>? arguments) {
        print('🟢 UsuarioEnLinea evento recibido');
        if (arguments != null && arguments.isNotEmpty) {
          try {
            final usuarioIdOnline = arguments[0] as int;
            print('🟢 Usuario en línea: $usuarioIdOnline');
            onUsuarioEnLinea?.call(usuarioIdOnline);
            developer.log('Usuario en línea: $usuarioIdOnline');
          } catch (e) {
            print('❌ Error procesando UsuarioEnLinea: $e');
          }
        }
      });

      _hubConnection.on('Error', (List<dynamic>? arguments) {
        print('⚠️ Error evento recibido');
        if (arguments != null && arguments.isNotEmpty) {
          try {
            final error = arguments[0] as String;
            print('⚠️ Error SignalR: $error');
            onError?.call(error);
            developer.log('Error SignalR: $error', level: 1000);
          } catch (e) {
            print('❌ Error procesando Error evento: $e');
          }
        }
      });

      // Conectar
      await _hubConnection.start();
      _isConnected = true;
      print('✅ Conectado a SignalR');

      // Registrarse en el servidor
      print('📝 Registrando usuario $usuarioId...');
      await _hubConnection.invoke('RegistrarUsuario', args: [usuarioId]);
      print('✅ Usuario $usuarioId registrado en SignalR');
    } catch (e) {
      _isConnected = false;
      print('❌ Error al conectar SignalR: $e');
      print('❌ Tipo de error: ${e.runtimeType}');
      onError?.call('Error de conexión: $e');
      rethrow;
    }
  }

  Future<void> enviarMensaje(int remitenteId, int destinatarioId, String contenido) async {
    if (!_isConnected) {
      print('❌ No conectado a SignalR');
      onError?.call('No conectado a SignalR');
      return;
    }

    try {
      print('📤 Enviando mensaje: $remitenteId → $destinatarioId');
      await _hubConnection.invoke('EnviarMensaje', args: [
        {
          'remitenteId': remitenteId,
          'destinatarioId': destinatarioId,
          'contenido': contenido,
        }
      ]);
      print('✅ Mensaje enviado vía SignalR');
      developer.log('Mensaje enviado vía SignalR');
    } catch (e) {
      print('❌ Error enviando mensaje: $e');
      developer.log('Error enviando mensaje: $e', level: 1000);
      onError?.call('Error al enviar: $e');
      rethrow;
    }
  }

  Future<void> marcarComoLeido(int mensajeId) async {
    if (!_isConnected) {
      print('⚠️ No conectado a SignalR, no se puede marcar como leído');
      return;
    }

    try {
      print('📝 Marcando mensaje $mensajeId como leído...');
      await _hubConnection.invoke('MarcarComoLeido', args: [mensajeId]);
      print('✅ Mensaje $mensajeId marcado como leído');
      developer.log('Mensaje $mensajeId marcado como leído');
    } catch (e) {
      print('❌ Error marcando como leído: $e');
      developer.log('Error marcando como leído: $e', level: 1000);
    }
  }

  Future<void> desconectar() async {
    try {
      print('🔌 Desconectando de SignalR...');
      if (_hubConnection.state == HubConnectionState.Connected) {
        await _hubConnection.stop();
      }
      _isConnected = false;
      print('✅ Desconectado de SignalR');
    } catch (e) {
      print('❌ Error desconectando: $e');
      developer.log('Error desconectando: $e', level: 1000);
    }
  }

  void dispose() {
    print('🗑️ Limpiando SignalRService...');
    desconectar();
  }
}