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
import com.example.marketsystem.navigation.MainAppScaffold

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

    // Observamos los estados (Asegúrate de que el ViewModel ahora guarde el idRol)
    val navigateToVendedor by loginViewModel.navigateToVendedor.collectAsState()
    val navigateToCliente by loginViewModel.navigateToCliente.collectAsState()

    // Necesitamos capturar el idRol que guardaste en el ViewModel tras el login exitoso
    // Supongamos que tienes un StateFlow llamado 'userRolId' en tu LoginViewModel
    val userRolId by loginViewModel.userRolId.collectAsState()

    LaunchedEffect(navigateToVendedor, navigateToCliente) {
        if (navigateToVendedor || navigateToCliente) {
            // Ambos van a "main", el Scaffold se encarga del resto
            navController.navigate("main") {
                popUpTo("login") { inclusive = true }
            }
        }
    }

    NavHost(
        navController = navController,
        startDestination = "login"
    ) {
        composable("login") {
            LoginScreen(
                viewModel = loginViewModel,
                onNavigateToRegister = { navController.navigate("registro") }
            )
        }

        composable("registro") {
            RegisterScreen(
                viewModel = registerViewModel,
                onNavigateBack = { navController.popBackStack() }
            )
        }

        // Esta es la nueva ruta que carga el diseño de AgroMisantla
        composable("main") {
            // Llamamos al archivo que creamos en el paso anterior (AppNavigation.kt)
            // Importa: com.example.marketsystem.navigation.MainAppScaffold
            MainAppScaffold(idRol = userRolId)
        }
    }
}