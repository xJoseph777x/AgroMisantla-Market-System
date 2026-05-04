package com.example.marketsystem

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import com.example.marketsystem.api.RetrofitClient
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.screens.LoginScreen
import com.example.marketsystem.screens.RegisterScreen
import com.example.marketsystem.ui.theme.MarketSystemTheme
import com.example.marketsystem.utils.TokenManager
import com.example.marketsystem.viewmodel.LoginViewModel
import com.example.marketsystem.viewmodel.RegisterViewModel

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // 1. Inicialización de dependencias
        val tokenManager = TokenManager(this)
        val authRepository = AuthRepository(RetrofitClient.apiService)

        // 2. Inicialización de ViewModels
        val loginViewModel = LoginViewModel(authRepository, tokenManager)
        val registerViewModel = RegisterViewModel(authRepository)

        setContent {
            // Asegúrate de que este nombre coincida con tu carpeta ui.theme
            MarketSystemTheme {
                MarketSystemApp(loginViewModel, registerViewModel)
            }
        }
    }
}

@Composable
fun MarketSystemApp(
    loginViewModel: LoginViewModel,
    registerViewModel: RegisterViewModel
) {
    val navController = rememberNavController()

    // Observamos los estados de navegación del Login
    val navigateToVendedor by loginViewModel.navigateToVendedor.collectAsState()
    val navigateToCliente by loginViewModel.navigateToCliente.collectAsState()

    // Manejo de navegación tras login exitoso
    LaunchedEffect(navigateToVendedor, navigateToCliente) {
        if (navigateToVendedor) {
            navController.navigate("vendedor_home") {
                popUpTo("login") { inclusive = true }
            }
        } else if (navigateToCliente) {
            navController.navigate("cliente_home") {
                popUpTo("login") { inclusive = true }
            }
        }
    }

    NavHost(
        navController = navController,
        startDestination = "login"
    ) {
        // Pantalla de Inicio de Sesión
        composable("login") {
            LoginScreen(
                viewModel = loginViewModel,
                onNavigateToRegister = {
                    navController.navigate("registro")
                }
            )
        }

        // Pantalla de Registro de Clientes
        composable("registro") {
            RegisterScreen(
                viewModel = registerViewModel,
                onNavigateBack = {
                    navController.popBackStack() // Regresa al Login
                }
            )
        }

        // --- Temporales (Para evitar errores de compilación) ---

        composable("vendedor_home") {
            Text("Bienvenido: Panel de Vendedor (En construcción)")
        }

        composable("cliente_home") {
            Text("Bienvenido: Panel de Cliente (En construcción)")
        }
    }
}