import 'package:flutter/material.dart';
import '../services/auth_service.dart';
import '../models/auth_models.dart';

class AuthProvider extends ChangeNotifier {
  final AuthService authService;

  AuthProvider({required this.authService});

  bool _isLoading = false;
  bool get isLoading => _isLoading;

  bool _isCheckingAuth = true;
  bool get isCheckingAuth => _isCheckingAuth;

  String? _errorMessage;
  String? get errorMessage => _errorMessage;

  String? _userNombre;
  String? get userNombre => _userNombre;

  String? _userApellido;
  String? get userApellido => _userApellido;

  String? _userCorreo;
  String? get userCorreo => _userCorreo;

  int? _userRole;
  int? get userRole => _userRole;

  int? _userId;
  int? get userId => _userId;

  String? _token;
  String? get token => _token;

  bool get isAuthenticated => _userNombre != null && _userNombre!.isNotEmpty;

  Future<bool> login(String correo, String contrasena) async {
    _setLoading(true);
    _errorMessage = null;

    final result = await authService.login(LoginRequest(
      correo: correo,
      contrasena: contrasena,
    ));

    _setLoading(false);

    if (result['success']) {
      final loginResponse = result['data'] as LoginResponse;
      _userNombre = loginResponse.nombre;
      _userApellido = loginResponse.apellido;
      _userCorreo = correo;
      _userRole = loginResponse.idRol;
      _userId = loginResponse.idUsuario;
      _token = loginResponse.token;

      // Guardar en storage
      await authService.saveUserId(loginResponse.idUsuario);

      print('✅ Login exitoso');
      print('👤 userId guardado en memory: $_userId');
      print('💾 userId guardado en storage: ${loginResponse.idUsuario}');

      // Verificar que se guardó
      final verify = await authService.getUserId();
      print('🔍 Verificación - userId en storage: $verify');

      notifyListeners();
      return true;
    } else {
      _errorMessage = result['message'];
      notifyListeners();
      return false;
    }
  }

  Future<bool> register(String nombre, String apellido, String correo, String contrasena) async {
    _setLoading(true);
    _errorMessage = null;

    final result = await authService.registro(RegistroRequest(
      nombre: nombre,
      apellido: apellido,
      correo: correo,
      contrasena: contrasena,
    ));

    _setLoading(false);

    if (result['success']) {
      // Hacer login automático después de registro
      print('📝 Registro exitoso, haciendo login automático...');
      final loginSuccess = await login(correo, contrasena);

      if (loginSuccess) {
        print('✅ Login automático completado después de registro');
        return true;
      } else {
        _errorMessage = 'Error al hacer login automático';
        print('❌ Error en login automático: $_errorMessage');
        notifyListeners();
        return false;
      }
    } else {
      _errorMessage = result['message'];
      notifyListeners();
      return false;
    }
  }

  Future<void> logout() async {
    await authService.logout();
    _userNombre = null;
    _userApellido = null;
    _userCorreo = null;
    _userRole = null;
    _userId = null;
    _token = null;
    notifyListeners();
    notifyListeners();
  }

  Future<void> checkAuthStatus() async {
    _isCheckingAuth = true;
    notifyListeners();

    print('🔍 Verificando estado de autenticación...');

    // Esperar un poco para asegurar que el storage está listo
    await Future.delayed(const Duration(milliseconds: 500));

    final isLogged = await authService.isLoggedIn();

    if (isLogged) {
      print('✅ Usuario tiene sesión activa');

      // Intentar 3 veces si falla la primera
      String? userIdStr;
      for (int i = 0; i < 3; i++) {
        userIdStr = await authService.getUserId();
        print('   - Intento ${i + 1}: userIdStr = $userIdStr');

        if (userIdStr != null && userIdStr.isNotEmpty) {
          break;
        }
        await Future.delayed(const Duration(milliseconds: 100));
      }

      final userData = await authService.getUserData();
      final token = await authService.getToken();

      print('📋 Datos leídos del storage:');
      print('   - nombre: ${userData['nombre']}');
      print('   - userIdStr: $userIdStr');
      print('   - token: ${token != null ? "Existe" : "null"}');

      _userNombre = userData['nombre'];
      _userApellido = userData['apellido'];
      _userCorreo = userData['correo'];
      _userRole = int.tryParse(userData['rol'] ?? '0');
      _userId = userIdStr != null ? int.tryParse(userIdStr) : null;
      _token = token;

      print('👤 userId después de parse: $_userId');
    } else {
      print('❌ No hay sesión activa');
    }

    _isCheckingAuth = false;
    notifyListeners();
  }

  void setUserId(int id) {
    _userId = id;
    notifyListeners();
  }

  void _setLoading(bool value) {
    _isLoading = value;
    notifyListeners();
  }

  String get fullName => '$_userNombre $_userApellido'.trim();
}