package com.example.marketsystem.navigation

import androidx.compose.foundation.layout.padding
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.currentBackStackEntryAsState
import androidx.navigation.compose.rememberNavController
// Importamos tus pantallas de la carpeta screens
import com.example.marketsystem.screens.HomeScreen
import com.example.marketsystem.screens.CategoriesScreen
import com.example.marketsystem.screens.ChatsScreen
import com.example.marketsystem.screens.PerfilScreen

@Composable
fun MainAppScaffold(idRol: Int) {
    val navController = rememberNavController()

    Scaffold(
        bottomBar = {
            // NavigationBar es el componente de Material 3 para el menú inferior
            NavigationBar(
                containerColor = Color(0xFF1B1B1B) // Color oscuro del diseño
            ) {
                val navBackStackEntry by navController.currentBackStackEntryAsState()
                val currentRoute = navBackStackEntry?.destination?.route

                // Lista de secciones basada en tu clase Screen.kt
                val items = listOf(
                    Screen.Inicio,
                    Screen.Categorias,
                    Screen.Chats,
                    Screen.Perfil
                )

                items.forEach { screen ->
                    NavigationBarItem(
                        icon = {
                            Icon(
                                imageVector = screen.icon,
                                contentDescription = screen.title
                            )
                        },
                        label = { Text(screen.title) },
                        selected = currentRoute == screen.route,
                        onClick = {
                            navController.navigate(screen.route) {
                                // Evita que se acumulen pantallas en el historial
                                popUpTo(navController.graph.startDestinationId) {
                                    saveState = true
                                }
                                launchSingleTop = true
                                restoreState = true
                            }
                        },
                        colors = NavigationBarItemDefaults.colors(
                            selectedIconColor = Color(0xFF8BC34A), // Verde AgroMisantla
                            selectedTextColor = Color(0xFF8BC34A),
                            unselectedIconColor = Color.Gray,
                            unselectedTextColor = Color.Gray,
                            indicatorColor = Color(0xFF2C2C1A) // Color de la burbuja de selección
                        )
                    )
                }
            }
        }
    ) { innerPadding ->
        // Aquí es donde las pantallas "viven" y cambian
        NavHost(
            navController = navController,
            startDestination = Screen.Inicio.route,
            modifier = Modifier.padding(innerPadding)
        ) {
            composable(Screen.Inicio.route) { HomeScreen() }
            composable(Screen.Categorias.route) { CategoriesScreen() }
            composable(Screen.Chats.route) { ChatsScreen() }
            composable(Screen.Perfil.route) { PerfilScreen(idRol = idRol) }
        }
    }
}