package com.example.marketsystem.screens

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color

@Composable
fun HomeScreen() {
    Column(
        modifier = Modifier
            .fillMaxSize()
            .background(Color(0xFF2C2C1A)), // Color de fondo oscuro de tu diseño
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Center
    ) {
        Text(
            text = "Pantalla de Inicio (AgroMisantla)",
            style = MaterialTheme.typography.headlineMedium,
            color = Color.White
        )
        // Aquí irá el buscador, categorías horizontales, etc., que definiremos luego.
    }
}