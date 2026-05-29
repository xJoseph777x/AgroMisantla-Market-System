import 'package:http/http.dart' as http;
import 'dart:convert';
import '../models/chat_models.dart';
import 'signalr_service.dart';
import 'dart:developer' as developer;

class ChatService {
  final String baseUrl;
  final String? token;
  late SignalRService signalRService;

  ChatService({
    required this.baseUrl,
    this.token,
  }) {
    signalRService = SignalRService(baseUrl: baseUrl);
  }

  bool get isConnected => signalRService.isConnected;

  // Obtener conversación con otro usuario
  Future<List<Mensaje>> obtenerConversacionCon(
      int usuarioActualId,
      int otroUsuarioId,
      ) async {
    try {
      print('🔌 obtenerConversacionCon()');
      print('   - usuarioActualId: $usuarioActualId');
      print('   - otroUsuarioId: $otroUsuarioId');

      if (usuarioActualId <= 0) {
        print('❌ usuarioActualId inválido: $usuarioActualId');
        return [];
      }
      if (otroUsuarioId <= 0) {
        print('❌ otroUsuarioId inválido: $otroUsuarioId');
        return [];
      }

      // URL correcta: /api/Mensaje/con/{otroUsuarioId}?usuarioId={usuarioActualId}
      final url = '$baseUrl/api/Mensaje/con/$otroUsuarioId?usuarioId=$usuarioActualId';
      print('📡 URL: $url');

      final response = await http.get(
        Uri.parse(url),
        headers: {
          'Content-Type': 'application/json',
          if (token != null) 'Authorization': 'Bearer $token',
        },
      );

      print('📊 Status: ${response.statusCode}');
      print('📄 Body: ${response.body}');

      if (response.statusCode == 200) {
        final List<dynamic> jsonData = jsonDecode(response.body);
        print('✅ Mensajes obtenidos: ${jsonData.length}');
        return jsonData.map((m) => Mensaje.fromJson(m)).toList();
      } else if (response.statusCode == 404) {
        print('⚠️ No hay mensajes entre estos usuarios');
        return [];
      } else if (response.statusCode == 400) {
        print('❌ Error 400: ${response.body}');
        return [];
      } else {
        print('❌ Error ${response.statusCode}');
        return [];
      }
    } catch (e) {
      print('❌ Exception: $e');
      return [];
    }
  }

  Future<bool> crearReporte(int vendedorId, int usuarioId, String motivo, String? descripcion) async {
    try {
      print('📤 Creando reporte contra vendedor $vendedorId');

      final response = await http.post(
        Uri.parse('$baseUrl/api/ReportesWeb'),
        headers: {
          'Content-Type': 'application/json',
          if (token != null) 'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'idVendedorReportado': vendedorId,
          'idUsuarioReportante': usuarioId,
          'motivo': motivo,
          'descripcion': descripcion,
        }),
      );

      print('📊 Status: ${response.statusCode}');
      print('📄 Body: ${response.body}');

      if (response.statusCode == 201) {
        print('✅ Reporte creado exitosamente');
        return true;
      } else {
        print('❌ Error: ${response.statusCode}');
        return false;
      }
    } catch (e) {
      print('❌ Exception: $e');
      return false;
    }
  }

  Future<bool> crearReporteCliente(int clienteId, int reportadoPorId, String motivo, String? descripcion) async {
    try {
      print('📤 Creando reporte contra cliente $clienteId');

      final response = await http.post(
        Uri.parse('$baseUrl/api/ReportesWeb/cliente'),
        headers: {
          'Content-Type': 'application/json',
          if (token != null) 'Authorization': 'Bearer $token',
        },
        body: jsonEncode({
          'clienteId': clienteId,
          'reportadoPorId': reportadoPorId,
          'motivo': motivo,
          'descripcion': descripcion,
        }),
      );

      print('📊 Status: ${response.statusCode}');
      print('📄 Body: ${response.body}');
      print('🔍 clienteId: $clienteId, reportadoPorId: $reportadoPorId');
      if (response.statusCode == 200) {
        print('✅ Reporte de cliente creado exitosamente');
        return true;
      } else {
        print('❌ Error: ${response.statusCode}');
        return false;
      }
    } catch (e) {
      print('❌ Exception: $e');
      return false;
    }
  }


  // Obtener todas las conversaciones
  Future<List<Conversacion>> obtenerConversaciones(int usuarioId) async {
    try {
      final response = await http.get(
        Uri.parse('$baseUrl/api/Mensaje/$usuarioId'),
        headers: {
          'Content-Type': 'application/json',
          if (token != null) 'Authorization': 'Bearer $token',
        },
      );

      if (response.statusCode == 200) {
        final List<dynamic> jsonData = jsonDecode(response.body);
        final mensajes = jsonData.map((m) => Mensaje.fromJson(m)).toList();

        // Agrupar mensajes por conversación
        final Map<int, List<Mensaje>> agrupados = {};
        for (var mensaje in mensajes) {
          final otroId = mensaje.remitenteId == usuarioId
              ? mensaje.destinatarioId
              : mensaje.remitenteId;
          agrupados.putIfAbsent(otroId, () => []).add(mensaje);
        }

        return agrupados.entries
            .map((e) => Conversacion.fromMensajes(usuarioId, e.value))
            .toList();
      } else {
        return [];
      }
    } catch (e) {
      developer.log('Error obtener conversaciones: $e');
      return [];
    }
  }

  // Obtener mensajes no leídos
  Future<List<Mensaje>> obtenerNoLeidos(int usuarioId) async {
    try {
      final response = await http.get(
        Uri.parse('$baseUrl/api/Mensaje/no-leidos/$usuarioId'),
        headers: {
          'Content-Type': 'application/json',
          if (token != null) 'Authorization': 'Bearer $token',
        },
      );

      if (response.statusCode == 200) {
        final List<dynamic> jsonData = jsonDecode(response.body);
        return jsonData.map((m) => Mensaje.fromJson(m)).toList();
      } else {
        return [];
      }
    } catch (e) {
      developer.log('Error obtener no leídos: $e');
      return [];
    }
  }

  // Conectar a SignalR
  Future<void> conectarSignalR(int usuarioId) async {
    try {
      await signalRService.conectar(usuarioId);
      developer.log('Conectado a SignalR como usuario $usuarioId');
    } catch (e) {
      developer.log('Error conectando SignalR: $e');
      rethrow;
    }
  }

  // Enviar mensaje vía SignalR
  Future<void> enviarMensajeSignalR(
      int remitenteId,
      int destinatarioId,
      String contenido,
      ) async {
    try {
      await signalRService.enviarMensaje(remitenteId, destinatarioId, contenido);
    } catch (e) {
      developer.log('Error enviando mensaje: $e');
      rethrow;
    }
  }

  // Marcar como leído vía SignalR
  Future<void> marcarComoLeidoSignalR(int mensajeId) async {
    try {
      await signalRService.marcarComoLeido(mensajeId);
    } catch (e) {
      developer.log('Error marcando como leído: $e');
    }
  }

  // Desconectar
  void desconectar() {
    signalRService.desconectar();
  }
}