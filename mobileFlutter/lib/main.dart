import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'config/theme.dart';
import 'config/api_client.dart';
import 'services/auth_service.dart';
import 'providers/auth_provider.dart';
import 'screens/auth/login_screen.dart';
import 'screens/home/home_screen.dart';

void main() {
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({Key? key}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    return MultiProvider(
      providers: [
        // Proveedores globales
        ChangeNotifierProvider(
          create: (context) {
            final apiClient = ApiClient();
            final authService = AuthService(apiClient);
            final authProvider = AuthProvider(authService: authService);
            // Inicializar verificación de autenticación
            authProvider.checkAuthStatus();
            return authProvider;
          },
        ),
      ],
      child: MaterialApp(
        title: 'Market Message',
        theme: AppTheme.lightTheme,
        debugShowCheckedModeBanner: false,
        initialRoute: '/',
        routes: {
          '/': (context) => const AuthWrapper(),
          '/login': (context) => const LoginScreen(),
          '/home': (context) => const HomeScreen(),
        },
      ),
    );
  }
}

class AuthWrapper extends StatelessWidget {
  const AuthWrapper({Key? key}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    final authProvider = Provider.of<AuthProvider>(context);

    // Mostrar loading mientras verifica
    if (authProvider.isCheckingAuth) {
      return const Scaffold(
        body: Center(
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              CircularProgressIndicator(),
              SizedBox(height: 16),
              Text('Verificando sesión...'),
            ],
          ),
        ),
      );
    }

    // Decidir a qué pantalla ir
    if (authProvider.isAuthenticated) {
      print('✅ Usuario autenticado, redirigiendo a Home');
      return const HomeScreen();
    } else {
      print('❌ Usuario no autenticado, redirigiendo a Login');
      return const LoginScreen();
    }
  }
}