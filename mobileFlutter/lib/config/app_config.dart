class AppConfig {
  static String get apiBaseUrl => 'https://marketsystem-api.azurewebsites.net';
  static String get imageBaseUrl => 'https://marketsystem-api.azurewebsites.net';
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