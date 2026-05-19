import 'package:dio/dio.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'app_config.dart';
import 'package:http/http.dart' as http;
import 'dart:convert';

class ApiClient {
  late Dio _dio;
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  ApiClient() {
    _dio = Dio(BaseOptions(
      // Asegurar que la baseUrl incluya /api
      baseUrl: '${AppConfig.apiBaseUrl}/api',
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
          print('Token añadido a: ${options.path}');
        } else {
          print('No hay token para: ${options.path}');
        }
        return handler.next(options);
      },
      onResponse: (response, handler) {
        print('Respuesta: ${response.statusCode} - ${response.requestOptions.path}');
        return handler.next(response);
      },
      onError: (error, handler) async {
        print('Error en peticion: ${error.response?.statusCode} - ${error.requestOptions.path}');

        if (error.response?.statusCode == 401) {
          final refreshed = await _refreshToken();
          if (refreshed) {
            final newToken = await _storage.read(key: 'jwt_token');
            error.requestOptions.headers['Authorization'] = 'Bearer $newToken';
            final response = await _dio.fetch(error.requestOptions);
            return handler.resolve(response);
          }
        }
        return handler.next(error);
      },
    ));

    // Logging interceptor
    _dio.interceptors.add(LogInterceptor(
      requestBody: true,
      responseBody: true,
      logPrint: (obj) => print(obj),
    ));
  }

  Future<bool> _refreshToken() async {
    try {
      final refreshToken = await _storage.read(key: 'refresh_token');
      if (refreshToken == null || refreshToken.isEmpty) {
        return false;
      }

      final response = await _dio.post('/auth/refresh-token',
          data: {'refreshToken': refreshToken});

      if (response.statusCode == 200) {
        final newToken = response.data['token'];
        final newRefreshToken = response.data['refreshToken'];

        await _storage.write(key: 'jwt_token', value: newToken);
        if (newRefreshToken != null) {
          await _storage.write(key: 'refresh_token', value: newRefreshToken);
        }

        return true;
      }
      return false;
    } catch (e) {
      return false;
    }
  }

  Future<http.Response> delete(String endpoint) async {
    try {
      final response = await _dio.delete(endpoint);
      return http.Response(
        jsonEncode(response.data),
        response.statusCode ?? 200,
      );
    } catch (e) {
      return http.Response(
        jsonEncode({'mensaje': e.toString()}),
        500,
      );
    }
  }
  Dio get dio => _dio;
}