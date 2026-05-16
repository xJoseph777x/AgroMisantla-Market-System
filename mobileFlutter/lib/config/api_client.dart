import 'package:dio/dio.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

class ApiClient {
  late Dio _dio;
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  ApiClient() {
    _dio = Dio(BaseOptions(
      // Para emulador Android usa 10.0.2.2, para dispositivo físico usa tu IP local
      baseUrl: 'http://10.0.2.2:5284/api',
      connectTimeout: const Duration(seconds: 30),
      receiveTimeout: const Duration(seconds: 30),
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
      },
    ));

    _addInterceptors();
  }

  void _addInterceptors() {
    // Interceptor para añadir token JWT a las peticiones
    _dio.interceptors.add(InterceptorsWrapper(
      onRequest: (options, handler) async {
        final token = await _storage.read(key: 'jwt_token');
        if (token != null && token.isNotEmpty) {
          options.headers['Authorization'] = 'Bearer $token';
          print('🔐 Token añadido a la petición: ${options.path}');
        } else {
          print('⚠️ No hay token disponible para: ${options.path}');
        }
        return handler.next(options);
      },
      onResponse: (response, handler) {
        print('✅ Respuesta exitosa: ${response.statusCode} - ${response.requestOptions.path}');
        return handler.next(response);
      },
      onError: (error, handler) async {
        print('❌ Error en petición: ${error.response?.statusCode} - ${error.requestOptions.path}');

        // Si el error es 401 (Unauthorized), intentar refrescar el token
        if (error.response?.statusCode == 401) {
          final refreshed = await _refreshToken();
          if (refreshed) {
            // Reintentar la petición original con el nuevo token
            print('🔄 Reintentando petición después de refresh token');
            final newToken = await _storage.read(key: 'jwt_token');
            error.requestOptions.headers['Authorization'] = 'Bearer $newToken';

            final response = await _dio.fetch(error.requestOptions);
            return handler.resolve(response);
          } else {
            // Si no se pudo refrescar, limpiar sesión
            await _clearSession();
            print('🚫 Sesión expirada, usuario debe volver a loguearse');
          }
        }
        return handler.next(error);
      },
    ));

    // Logging interceptor para debug
    _dio.interceptors.add(LogInterceptor(
      requestBody: true,
      responseBody: true,
      requestHeader: true,
      logPrint: (obj) => print(obj),
    ));
  }

  Future<bool> _refreshToken() async {
    try {
      final refreshToken = await _storage.read(key: 'refresh_token');
      if (refreshToken == null || refreshToken.isEmpty) {
        print('❌ No hay refresh token disponible');
        return false;
      }

      print('🔄 Intentando refrescar token...');
      final response = await _dio.post('/auth/refresh-token',
          data: {'refreshToken': refreshToken});

      if (response.statusCode == 200) {
        final newToken = response.data['token'];
        final newRefreshToken = response.data['refreshToken'];

        await _storage.write(key: 'jwt_token', value: newToken);
        if (newRefreshToken != null) {
          await _storage.write(key: 'refresh_token', value: newRefreshToken);
        }

        print('✅ Token refrescado exitosamente');
        return true;
      }
      return false;
    } catch (e) {
      print('❌ Error al refrescar token: $e');
      return false;
    }
  }

  Future<void> _clearSession() async {
    await _storage.deleteAll();
  }

  Dio get dio => _dio;

  // Método para actualizar la base URL si es necesario
  void updateBaseUrl(String newBaseUrl) {
    _dio.options.baseUrl = newBaseUrl;
  }

  // Método para añadir headers personalizados temporalmente
  void addHeader(String key, String value) {
    _dio.options.headers[key] = value;
  }

  // Método para remover headers
  void removeHeader(String key) {
    _dio.options.headers.remove(key);
  }
}