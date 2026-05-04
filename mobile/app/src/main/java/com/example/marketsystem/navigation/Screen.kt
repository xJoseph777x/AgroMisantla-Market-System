package com.example.marketsystem.navigation

import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Email
import androidx.compose.material.icons.filled.Home
import androidx.compose.material.icons.filled.List
import androidx.compose.material.icons.filled.Person
import androidx.compose.ui.graphics.vector.ImageVector

// Sealed class para definir rutas fijas de navegación y sus iconos
sealed class Screen(val route: String, val title: String, val icon: ImageVector) {
    object Inicio : Screen("home", "Inicio", Icons.Default.Home)
    object Categorias : Screen("categories", "Categorías", Icons.Default.List)
    object Chats : Screen("chats", "Chats", Icons.Default.Email)
    object Perfil : Screen("profile", "Perfil", Icons.Default.Person)
}