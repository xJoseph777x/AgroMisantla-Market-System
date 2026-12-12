import 'package:http/http.dart' as http;
import 'dart:io';
import '../config/app_config.dart';
import 'dart:convert';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

class ImagenService {
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  Future<String?> subirImagen(File archivo) async {
    try {
      final uri = Uri.parse('${AppConfig.apiBaseUrl}/api/Imagen/subir');
      final request = http.MultipartRequest('POST', uri);

      // El endpoint requiere autenticación
      final token = await _storage.read(key: 'jwt_token');
      if (token != null) {
        request.headers['Authorization'] = 'Bearer $token';
      }

      request.files.add(await http.MultipartFile.fromPath(
        'archivo',
        archivo.path,
      ));

      final response = await request.send();
      final body = await response.stream.bytesToString();

      print('📊 Status subida: ${response.statusCode}');
      print('📄 Body: $body');

      if (response.statusCode == 200) {
        final json = jsonDecode(body);
        return json['url'];
      }
      return null;
    } catch (e) {
      print('❌ Error subiendo imagen: $e');
      return null;
    }
  }
}