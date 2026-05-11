package com.example.marketsystem.navigation

import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.*
import androidx.compose.ui.graphics.vector.ImageVector

sealed class Screen(val route: String, val title: String, val icon: ImageVector? = null) {
    // Flujo de Autenticación
    object Login : Screen("login", "Login")
    object Register : Screen("register", "Registro")

    // Flujo Principal (BottomBar)
    object Home : Screen("home", "Inicio", Icons.Default.Home)
    object Productos : Screen("productos", "Productos", Icons.Default.ShoppingCart)
    object Mensajes : Screen("mensajes", "Mensajes", Icons.Default.Email)
    object Perfil : Screen("perfil", "Perfil", Icons.Default.Person)
}

val bottomNavItems = listOf(
    Screen.Home,
    Screen.Productos,
    Screen.Mensajes,
    Screen.Perfil
)