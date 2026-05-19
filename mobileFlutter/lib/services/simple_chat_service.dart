import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:signalr_netcore/signalr_client.dart';
import '../config/app_config.dart';

class SimpleChatService {
  final FlutterSecureStorage _storage = const FlutterSecureStorage();
  HubConnection? _connection;
  bool _isConnected = false;

  bool get isConnected => _isConnected;

  // Callbacks
  Function? onConnected;
  Function(dynamic)? onMessageReceived;
  Function(String)? onError;

  Future<void> connect() async {
    print('SimpleChat: Conectando...');

    try {
      final token = await _storage.read(key: 'jwt_token');
      print('SimpleChat: Token: ${token != null ? "SI" : "NO"}');

      final options = HttpConnectionOptions(
        accessTokenFactory: () async => token ?? '',
        transport: HttpTransportType.WebSockets,
        skipNegotiation: true,
      );

      _connection = HubConnectionBuilder()
          .withUrl('${AppConfig.apiBaseUrl}/chatHub', options: options)
          .build();

      // Registrar eventos
      _connection!.on('Connected', (data) {
        print('SimpleChat: Connected event: $data');
        _isConnected = true;
        onConnected?.call();
      });

      _connection!.on('ReceiveMessage', (data) {
        print('SimpleChat: ReceiveMessage: $data');
        onMessageReceived?.call(data);
      });

      _connection!.on('Error', (data) {
        print('SimpleChat: Error: $data');
        onError?.call(data.toString());
      });

      await _connection!.start();
      print('SimpleChat: Conexión iniciada');

      // Pequeña espera para que se registre el evento Connected
      await Future.delayed(Duration(seconds: 1));

    } catch (e) {
      print('SimpleChat: Error: $e');
      _isConnected = false;
      onError?.call(e.toString());
    }
  }

  Future<void> sendMessage(int remitenteId, int destinatarioId, String contenido) async {
    if (!_isConnected) {
      print('SimpleChat: No conectado');
      return;
    }

    try {
      await _connection!.invoke('SendMessage', args: [remitenteId, destinatarioId, contenido]);
      print('SimpleChat: Mensaje enviado');
    } catch (e) {
      print('SimpleChat: Error al enviar: $e');
      onError?.call(e.toString());
    }
  }

  Future<void> disconnect() async {
    if (_connection != null) {
      await _connection!.stop();
      _isConnected = false;
      print('SimpleChat: Desconectado');
    }
  }
}