import 'package:dio/dio.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../config/api_client.dart';
import '../models/auth_models.dart';

class AuthService {
  final ApiClient _apiClient;
  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  AuthService(this._apiClient);

  Future<Map<String, dynamic>> registro(RegistroRequest request) async {
    try {
      final response = await _apiClient.dio.post('/auth/registro', data: request.toJson());

      if (response.statusCode == 201) {
        final registroResponse = RegistroResponse.fromJson(response.data);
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
      if (e.response?.statusCode == 409) {
        return {
          'success': false,
          'message': e.response?.data['mensaje'] ?? 'El correo ya está registrado',
          'statusCode': 409,
        };
      }
      return {
        'success': false,
        'message': 'Error al registrar usuario',
        'statusCode': e.response?.statusCode ?? 500,
      };
    } catch (e) {
      return {
        'success': false,
        'message': 'Error de conexión',
      };
    }
  }

  Future<Map<String, dynamic>> login(LoginRequest request) async {
    try {
      final response = await _apiClient.dio.post('/auth/login', data: request.toJson());

      if (response.statusCode == 200) {
        final loginResponse = LoginResponse.fromJson(response.data);

        // Guardar token y datos del usuario
        await _storage.write(key: 'jwt_token', value: loginResponse.token);
        await _storage.write(key: 'user_nombre', value: loginResponse.nombre);
        await _storage.write(key: 'user_apellido', value: loginResponse.apellido);
        await _storage.write(key: 'user_correo', value: request.correo);
        await _storage.write(key: 'user_role', value: loginResponse.idRol.toString());
        await _storage.write(key: 'user_id', value: loginResponse.idUsuario.toString());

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
      String message = 'Error al iniciar sesión';

      if (e.response?.statusCode == 401) {
        message = e.response?.data['mensaje'] ?? 'Contraseña incorrecta';
      } else if (e.response?.statusCode == 404) {
        message = e.response?.data['mensaje'] ?? 'Correo no registrado';
      }

      return {
        'success': false,
        'message': message,
        'statusCode': e.response?.statusCode ?? 500,
      };
    } catch (e) {
      return {
        'success': false,
        'message': 'Error de conexión',
      };
    }
  }

  Future<void> logout() async {
    await _storage.deleteAll();
  }

  Future<String?> getToken() async {
    return await _storage.read(key: 'jwt_token');
  }

  Future<Map<String, String?>> getUserData() async {
    return {
      'nombre': await _storage.read(key: 'user_nombre'),
      'apellido': await _storage.read(key: 'user_apellido'),
      'correo': await _storage.read(key: 'user_correo'),
      'rol': await _storage.read(key: 'user_role'),
    };
  }

  Future<bool> isLoggedIn() async {
    final token = await getToken();
    return token != null && token.isNotEmpty;
  }
  //Evento para obtener el id del usuario
  Future<String?> getUserId() async {
    return await _storage.read(key: 'user_id');
  }

  Future<void> saveUserId(int userId) async {
    await _storage.write(key: 'user_id', value: userId.toString());
    print('💾 userId guardado en storage: $userId');

    // Verificar que se guardó
    final verify = await _storage.read(key: 'user_id');
    print('✅ userId verificado en storage: $verify');
  }
}