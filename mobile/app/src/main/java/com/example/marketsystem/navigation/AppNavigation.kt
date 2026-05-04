package com.example.marketsystem.navigation

import androidx.compose.foundation.layout.padding
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.navigation.NavHostController
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.currentBackStackEntryAsState
import androidx.navigation.compose.rememberNavController
// Importamos las pantallas que creamos en el PASO 2
import com.example.marketsystem.screens.HomeScreen
import com.example.marketsystem.screens.CategoriesScreen // Descomenta cuando los crees
import com.example.marketsystem.screens.ChatsScreen      // Descomenta cuando los crees
// import com.example.marketsystem.screens.PerfilScreen   // Lo crearemos luego

@Composable
fun MainAppScaffold(idRol: Int) {
    // El controlador de navegación principal
    val navController = rememberNavController()

    Scaffold(
        bottomBar = {
            // Diseño de la barra inferior (Bottom Navigation)
            NavigationBar(containerColor = Color(0xFF1B1B1B)) { // Fondo oscuro
                val navBackStackEntry by navController.currentBackStackEntryAsState()
                val currentRoute = navBackStackEntry?.destination?.route

                // Lista de pantallas que aparecen en la barra inferior
                val items = listOf(Screen.Inicio, Screen.Categorias, Screen.Chats, Screen.Perfil)

                items.forEach { screen ->
                    NavigationBarItem(
                        icon = { Icon(screen.icon, contentDescription = screen.title) },
                        label = { Text(screen.title) },
                        selected = currentRoute == screen.route,
                        onClick = {
                            // Lógica de navegación estándar para BottomBar (evita pilas de pantallas)
                            navController.navigate(screen.route) {
                                popUpTo(navController.graph.startDestinationId) { saveState = true }
                                launchSingleTop = true
                                restoreState = true
                            }
                        },
                        colors = NavigationBarItemDefaults.colors(
                            selectedIconColor = Color(0xFF8BC34A), // Verde Agro
                            unselectedIconColor = Color.Gray,
                            selectedTextColor = Color(0xFF8BC34A),
                            unselectedTextColor = Color.Gray
                        )
                    )
                }
            }
        }
    ) { innerPadding ->
        // Contenedor que cambia el contenido central
        NavHost(
            navController = navController,
            startDestination = Screen.Inicio.route,
            modifier = Modifier.padding(innerPadding)
        ) {
            // Definimos qué Composable se dibuja para cada ruta
            composable(Screen.Inicio.route) { HomeScreen() }
            composable(Screen.Categorias.route) {
                CategoriesScreen() // Coméntalo por ahora si no has creado el archivo
                Text("Categorías PlaceHolder", modifier = Modifier.padding(innerPadding))
            }
            composable(Screen.Chats.route) {
                ChatsScreen() // Coméntalo por ahora si no has creado el archivo
                Text("Chats PlaceHolder", modifier = Modifier.padding(innerPadding))
            }
            composable(Screen.Perfil.route) {
                // Aquí llamaremos a la lógica de Vendedor vs Cliente (PASO 5)
                // PerfilScreen(idRol)
                Text("Perfil PlaceHolder. Rol: $idRol", modifier = Modifier.padding(innerPadding))
            }
        }
    }
}