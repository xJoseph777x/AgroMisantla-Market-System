import 'package:flutter/foundation.dart';

class AppConfig {
  static String get apiBaseUrl =>
      kIsWeb ? 'http://localhost:5284' : 'http://10.0.2.2:5284';

  static String get imageBaseUrl =>
      kIsWeb ? 'http://localhost:5284' : 'http://10.0.2.2:5284';

  static String get signalRHubUrl => '$apiBaseUrl/hub/mensajes';

  static String getImageUrl(String imagePath) {
    if (imagePath.startsWith('http')) {
      return imagePath;
    }
    if (imagePath.startsWith('/uploads/')) {
      return '$imageBaseUrl$imagePath';
    }
    return '$imageBaseUrl/uploads/productos/$imagePath';
  }

  static void printConfig() {
    print('AppConfig: apiBaseUrl = $apiBaseUrl');
    print('AppConfig: signalRHubUrl = $signalRHubUrl');
  }
}