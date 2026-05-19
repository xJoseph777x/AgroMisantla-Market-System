class AppConfig {
  static const String apiBaseUrl = 'http://10.0.2.2:5284';
  static const String imageBaseUrl = 'http://10.0.2.2:5284';

  // URL correcta del Hub (debe coincidir con MapHub en Program.cs)
  static const String signalRHubUrl = '$apiBaseUrl/hub/mensajes';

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