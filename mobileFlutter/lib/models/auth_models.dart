// Request Models
class RegistroRequest {
  final String nombre;
  final String apellido;
  final String correo;
  final String contrasena;

  RegistroRequest({
    required this.nombre,
    required this.apellido,
    required this.correo,
    required this.contrasena,
  });

  Map<String, dynamic> toJson() => {
    'nombre': nombre,
    'apellido': apellido,
    'correo': correo,
    'contrasena': contrasena,
  };
}

class LoginRequest {
  final String correo;
  final String contrasena;

  LoginRequest({
    required this.correo,
    required this.contrasena,
  });

  Map<String, dynamic> toJson() => {
    'correo': correo,
    'contrasena': contrasena,
  };
}

// Response Models
class RegistroResponse {
  final String mensaje;
  final String correo;
  final int idRol;

  RegistroResponse({
    required this.mensaje,
    required this.correo,
    required this.idRol,
  });

  factory RegistroResponse.fromJson(Map<String, dynamic> json) {
    return RegistroResponse(
      mensaje: json['mensaje'] ?? '',
      correo: json['correo'] ?? '',
      idRol: json['idRol'] ?? 0,
    );
  }
}

class LoginResponse {
  final String token;
  final String mensaje;
  final int idRol;
  final String nombre;
  final String apellido;

  LoginResponse({
    required this.token,
    required this.mensaje,
    required this.idRol,
    required this.nombre,
    required this.apellido,
  });

  factory LoginResponse.fromJson(Map<String, dynamic> json) {
    return LoginResponse(
      token: json['token'] ?? '',
      mensaje: json['mensaje'] ?? '',
      idRol: json['idRol'] ?? 0,
      nombre: json['nombre'] ?? '',
      apellido: json['apellido'] ?? '',
    );
  }
}

// Modelo auxiliar para el usuario en la app
class AppUser {
  final int id; // Necesitaremos obtener el ID de otro endpoint o del token
  final String nombre;
  final String apellido;
  final String correo;
  final int idRol;

  AppUser({
    required this.id,
    required this.nombre,
    required this.apellido,
    required this.correo,
    required this.idRol,
  });
}