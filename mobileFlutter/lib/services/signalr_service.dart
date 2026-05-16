import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:signalr_netcore/signalr_client.dart';

class SignalRService {
  late HubConnection _connection;
  final _storage = const FlutterSecureStorage();

  Future<void> connect() async {
    // Obtener el JWT guardado (si existe)
    final token = await _storage.read(key: 'jwt_token') ?? '';

    final httpConnectionOptions = HttpConnectionOptions(
      accessTokenFactory: () async => token,
    );

    _connection = HubConnectionBuilder()
        .withUrl('http://10.0.2.2:5284/hubs/mensaje',
        options: httpConnectionOptions)
        .withAutomaticReconnect()
        .build();

    _connection.on('RecebirMensaje', (arguments) {
      if (arguments != null && arguments.isNotEmpty) {
        print('✓ Mensaje recibido: ${arguments[0]}');
      }
    });

    _connection.on('MensajeEnviado', (arguments) {
      if (arguments != null && arguments.isNotEmpty) {
        print('✓ Mensaje enviado confirmado: ${arguments[0]}');
      }
    });

    _connection.on('MensajeLeido', (arguments) {
      if (arguments != null && arguments.isNotEmpty) {
        print('✓ Mensaje leído: ${arguments[0]}');
      }
    });

    _connection.on('Error', (arguments) {
      if (arguments != null && arguments.isNotEmpty) {
        print('✗ Error del servidor: ${arguments[0]}');
      }
    });

    try {
      await _connection.start();
      print('✓ Conectado a SignalR');
    } catch (e) {
      print('✗ Error conectando: $e');
    }
  }

  Future<void> enviarMensaje(
      int remitenteId, int destinatarioId, String contenido) async {
    try {
      await _connection.invoke('EnviarMensaje',
          args: [remitenteId, destinatarioId, contenido]);
      print('Mensaje enviado');
    } catch (e) {
      print('Error enviando: $e');
    }
  }

  Future<void> marcarComoLeido(int mensajeId, int remitenteId) async {
    try {
      await _connection.invoke('MarcarComoLeido',
          args: [mensajeId, remitenteId]);
      print('Marcado como leído');
    } catch (e) {
      print('Error: $e');
    }
  }

  Future<void> disconnect() async {
    await _connection.stop();
    print('Desconectado');
  }
}