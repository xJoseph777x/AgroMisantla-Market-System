import 'package:dio/dio.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../config/api_client.dart';
import '../models/auth_models.dart';

class AuthService {
  final ApiClient _apiClient;
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  AuthService(this._apiClient);

  /// Registrar un nuevo usuario
  Future<Map<String, dynamic>> registro(RegistroRequest request) async {
    try {
      print('📝 Intentando registrar usuario: ${request.correo}');

      final response = await _apiClient.dio.post('/auth/registro', data: request.toJson());

      if (response.statusCode == 201) {
        final registroResponse = RegistroResponse.fromJson(response.data);
        print('✅ Usuario registrado exitosamente: ${registroResponse.correo}');

        return {
          'success': true,
          'data': registroResponse,
          'statusCode': response.statusCode,
        };
      }

      return {
        'success': false,
        'message': 'Error al registrar usuario',
        'statusCode': response.statusCode,
      };
    } on DioException catch (e) {
      print('❌ Error en registro: ${e.response?.statusCode} - ${e.response?.data}');

      if (e.response?.statusCode == 409) {
        return {
          'success': false,
          'message': e.response?.data['mensaje'] ?? 'El correo ya está registrado',
          'statusCode': 409,
        };
      }

      return {
        'success': false,
        'message': 'Error al registrar usuario: ${e.message}',
        'statusCode': e.response?.statusCode ?? 500,
      };
    } catch (e) {
      print('❌ Error inesperado en registro: $e');
      return {
        'success': false,
        'message': 'Error de conexión con el servidor',
      };
    }
  }

  /// Iniciar sesión
  Future<Map<String, dynamic>> login(LoginRequest request) async {
    try {
      print('🔐 Intentando login: ${request.correo}');

      final response = await _apiClient.dio.post('/auth/login', data: request.toJson());

      if (response.statusCode == 200) {
        final loginResponse = LoginResponse.fromJson(response.data);

        // Guardar token y datos del usuario
        await _storage.write(key: 'jwt_token', value: loginResponse.token);
        await _storage.write(key: 'user_nombre', value: loginResponse.nombre);
        await _storage.write(key: 'user_apellido', value: loginResponse.apellido);
        await _storage.write(key: 'user_correo', value: request.correo);
        await _storage.write(key: 'user_role', value: loginResponse.idRol.toString());

        print('✅ Login exitoso para: ${loginResponse.nombre} ${loginResponse.apellido}');
        print('📋 Rol de usuario: ${loginResponse.idRol}');

        return {
          'success': true,
          'data': loginResponse,
          'statusCode': response.statusCode,
        };
      }

      return {
        'success': false,
        'message': 'Error desconocido',
        'statusCode': response.statusCode,
      };
    } on DioException catch (e) {
      print('❌ Error en login: ${e.response?.statusCode}');

      String message = 'Error al iniciar sesión';

      if (e.response?.statusCode == 401) {
        message = e.response?.data['mensaje'] ?? 'Contraseña incorrecta';
        print('🔑 Contraseña incorrecta para: ${request.correo}');
      } else if (e.response?.statusCode == 404) {
        message = e.response?.data['mensaje'] ?? 'Correo no registrado';
        print('📧 Correo no registrado: ${request.correo}');
      } else if (e.response?.statusCode == 500) {
        message = 'Error interno del servidor';
        print('💥 Error 500 en el servidor');
      }

      return {
        'success': false,
        'message': message,
        'statusCode': e.response?.statusCode ?? 500,
      };
    } catch (e) {
      print('❌ Error inesperado en login: $e');
      return {
        'success': false,
        'message': 'Error de conexión. Verifica tu internet',
      };
    }
  }

  /// Cerrar sesión - eliminar todos los datos locales
  Future<void> logout() async {
    print('🚪 Cerrando sesión...');
    await _storage.deleteAll();
    print('✅ Sesión cerrada y datos eliminados');
  }

  /// Obtener el token JWT actual
  Future<String?> getToken() async {
    return await _storage.read(key: 'jwt_token');
  }

  /// Obtener los datos del usuario guardados localmente
  Future<Map<String, String?>> getUserData() async {
    return {
      'nombre': await _storage.read(key: 'user_nombre'),
      'apellido': await _storage.read(key: 'user_apellido'),
      'correo': await _storage.read(key: 'user_correo'),
      'rol': await _storage.read(key: 'user_role'),
    };
  }

  /// Verificar si hay una sesión activa
  Future<bool> isLoggedIn() async {
    final token = await getToken();
    final isLogged = token != null && token.isNotEmpty;
    print('🔍 Estado de sesión: ${isLogged ? "Autenticado" : "No autenticado"}');
    return isLogged;
  }

  /// Obtener el rol del usuario actual
  Future<int?> getUserRole() async {
    final roleStr = await _storage.read(key: 'user_role');
    return roleStr != null ? int.tryParse(roleStr) : null;
  }

  /// Actualizar el token manualmente (útil después de refresh)
  Future<void> updateToken(String newToken) async {
    await _storage.write(key: 'jwt_token', value: newToken);
    print('🔄 Token actualizado manualmente');
  }

  // Agrega estos métodos al AuthService

  Future<void> saveUserId(int userId) async {
    await _storage.write(key: 'user_id', value: userId.toString());
    print('UserId guardado: $userId');
  }

  Future<String?> getUserId() async {
    return await _storage.read(key: 'user_id');
  }

  Future<void> verificarToken() async {
    final token = await _storage.read(key: 'jwt_token');
    print('Token almacenado: ${token != null ? "SI" : "NO"}');
    if (token != null && token.isNotEmpty) {
      print('Token (primeros 50 chars): ${token.substring(0, token.length > 50 ? 50 : token.length)}...');
    }
  }
}