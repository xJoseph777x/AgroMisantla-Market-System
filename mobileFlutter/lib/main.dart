import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'config/theme.dart';
import 'config/app_config.dart';
import 'config/api_client.dart';
import 'services/auth_service.dart';
import 'services/product_service.dart';
import 'services/chat_service.dart';
import 'providers/auth_provider.dart';
import 'providers/product_provider.dart';
import 'providers/chat_provider.dart';
import 'screens/auth/login_screen.dart';
import 'screens/home/home_screen.dart';
import 'screens/products/products_screen.dart';
import 'screens/profile/profile_screen.dart';
import 'screens/chat/chat_list_screen.dart';
import 'screens/products/create_product_screen.dart';

void main() {
  AppConfig.printConfig();
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({Key? key}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    return MultiProvider(
      providers: [
        ChangeNotifierProvider(
          create: (context) {
            final apiClient = ApiClient();
            final authService = AuthService(apiClient);
            final authProvider = AuthProvider(authService: authService);
            authProvider.checkAuthStatus();
            return authProvider;
          },
        ),
        ChangeNotifierProvider(
          create: (context) {
            final apiClient = ApiClient();
            final productService = ProductService(
              apiClient,
              baseUrl: AppConfig.apiBaseUrl,
              token: null,
            );
            return ProductProvider(productService: productService);
          },
        ),
        ChangeNotifierProvider(
          create: (context) {
            final authProvider = Provider.of<AuthProvider>(context, listen: false);
            final token = authProvider.token;

            return ChatProvider(
              baseUrl: AppConfig.apiBaseUrl,
              token: token,
            );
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
          '/home': (context) => const MainScreen(initialIndex: 0),
          '/products': (context) => const MainScreen(initialIndex: 1),
          '/chat': (context) => const MainScreen(initialIndex: 2),
          '/profile': (context) => const MainScreen(initialIndex: 3),
          '/create-product': (context) => const CreateProductScreen(),
        },
      ),
    );
  }
}

// Wrapper para verificar autenticación
class AuthWrapper extends StatelessWidget {
  const AuthWrapper({Key? key}) : super(key: key);

  @override
  Widget build(BuildContext context) {
    final authProvider = Provider.of<AuthProvider>(context);

    if (authProvider.isCheckingAuth) {
      return const Scaffold(
        body: Center(
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              CircularProgressIndicator(),
              SizedBox(height: 16),
              Text('Verificando sesion...'),
            ],
          ),
        ),
      );
    }

    if (authProvider.isAuthenticated) {
      return const MainScreen(initialIndex: 0);
    } else {
      return const LoginScreen();
    }
  }
}

// Pantalla principal con BottomNavigationBar
class MainScreen extends StatefulWidget {
  final int initialIndex;

  const MainScreen({
    Key? key,
    this.initialIndex = 0,
  }) : super(key: key);

  @override
  State<MainScreen> createState() => _MainScreenState();
}

class _MainScreenState extends State<MainScreen> {
  late int _currentIndex;

  static _MainScreenState? _instance;
  static _MainScreenState? get state => _instance;

  final List<Widget> _screens = [
    const HomeScreen(),
    const ProductsScreen(),
    const ChatListScreen(),
    const ProfileScreen(),
  ];

  final List<String> _titles = [
    'Inicio',
    'Productos',
    'Mensajes',
    'Perfil',
  ];

  @override
  void initState() {
    super.initState();
    _instance = this;
    _currentIndex = widget.initialIndex;
  }

  @override
  void dispose() {
    _instance = null;
    super.dispose();
  }

  // Método público para cambiar de pestaña desde otros widgets
  void changeIndex(int index) {
    setState(() {
      _currentIndex = index;
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: IndexedStack(
        index: _currentIndex,
        children: _screens,
      ),
      bottomNavigationBar: BottomNavigationBar(
        type: BottomNavigationBarType.fixed,
        currentIndex: _currentIndex,
        onTap: (index) {
          setState(() {
            _currentIndex = index;
          });
        },
        items: const [
          BottomNavigationBarItem(
            icon: Icon(Icons.home_outlined),
            activeIcon: Icon(Icons.home),
            label: 'Inicio',
          ),
          BottomNavigationBarItem(
            icon: Icon(Icons.shopping_bag_outlined),
            activeIcon: Icon(Icons.shopping_bag),
            label: 'Productos',
          ),
          BottomNavigationBarItem(
            icon: Icon(Icons.chat_bubble_outline),
            activeIcon: Icon(Icons.chat_bubble),
            label: 'Mensajes',
          ),
          BottomNavigationBarItem(
            icon: Icon(Icons.person_outline),
            activeIcon: Icon(Icons.person),
            label: 'Perfil',
          ),
        ],
      ),
    );
  }
}