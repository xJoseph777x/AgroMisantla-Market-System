import 'package:flutter/material.dart';
import '../services/auth_service.dart';
import '../models/auth_models.dart';

class AuthProvider extends ChangeNotifier {
  final AuthService authService;

  AuthProvider({required this.authService});

  bool _isLoading = false;
  bool get isLoading => _isLoading;

  bool _isCheckingAuth = true;  // ✅ NUEVO: estado de verificación inicial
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
      notifyListeners();
      return true;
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
    notifyListeners();
  }

  Future<void> checkAuthStatus() async {
    _isCheckingAuth = true;
    notifyListeners();

    final isLogged = await authService.isLoggedIn();
    print('🔍 Verificando autenticación: isLogged = $isLogged');

    if (isLogged) {
      final userData = await authService.getUserData();
      print('📱 Datos de usuario recuperados: ${userData['nombre']} ${userData['apellido']}');

      _userNombre = userData['nombre'];
      _userApellido = userData['apellido'];
      _userCorreo = userData['correo'];
      _userRole = int.tryParse(userData['rol'] ?? '0');

      print('✅ Sesión restaurada para: $_userNombre $_userApellido');
    } else {
      print('⚠️ No hay sesión guardada');
    }

    _isCheckingAuth = false;
    notifyListeners();
  }

  void _setLoading(bool value) {
    _isLoading = value;
    notifyListeners();
  }

  String get fullName => '$_userNombre $_userApellido'.trim();
}