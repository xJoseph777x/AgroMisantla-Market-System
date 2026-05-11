package com.example.marketsystem.utils

object Constants {
    // Si usas el emulador de Android Studio, 10.0.2.2 es el localhost de tu PC [cite: 16]
    const val BASE_URL = "http://10.0.2.2:5284/api/"
    const val TIMEOUT_SECONDS = 30L

    object Endpoints {
        const val LOGIN = "auth/login"
        const val PRODUCTOS = "productos"

    }
}