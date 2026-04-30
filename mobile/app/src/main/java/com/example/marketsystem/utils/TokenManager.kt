package com.example.marketsystem.utils
import android.content.Context
import android.content.SharedPreferences

class TokenManager (private val context: Context){
    private val preferences = context.getSharedPreferences("market_prefs", Context.MODE_PRIVATE)

    fun saveToken(token: String) {
        // Guarda el JWT que envía el backend al hacer login
        preferences.edit().putString("jwt_token", token).apply()
    }

    fun getToken(): String? {
        // Recupera el token para que el AuthInterceptor lo use en las peticiones [cite: 44, 47]
        return preferences.getString("jwt_token", null)
    }

    fun clearToken() {
        // Elimina el token cuando el usuario cierra sesión [cite: 47]
        preferences.edit().remove("jwt_token").apply()
    }
}