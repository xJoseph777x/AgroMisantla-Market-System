package com.example.marketsystem.ui.theme

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color

// Definimos unos colores básicos (Verde agrícola para el sistema)
val GreenPrimary = Color(0xFF2E7D32)
val GreenSecondary = Color(0xFF455A64)
val Background = Color(0xFFF5F5F5)

private val LightColorScheme = lightColorScheme(
    primary = GreenPrimary,
    secondary = GreenSecondary,
    background = Background
)

@Composable
fun MarketSystemTheme(content: @Composable () -> Unit) {
    MaterialTheme(
        colorScheme = LightColorScheme,
        content = content
    )
}