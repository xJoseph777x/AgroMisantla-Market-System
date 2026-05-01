package com.example.marketsystem.repository

import com.example.marketsystem.api.ApiService
import com.example.marketsystem.models.LoginRequest
import com.example.marketsystem.models.LoginResponse
import retrofit2.HttpException

class AuthRepository(private val apiService: ApiService) {

    suspend fun login(correo: String, contrasena: String): Result<LoginResponse> {
        return try {
            val response = apiService.login(LoginRequest(correo, contrasena))
            Result.success(response)
        } catch (e: HttpException) {
            // Manejo de errores específicos del backend
            val mensaje = when(e.code()) {
                401 -> "Credenciales incorrectas"
                404 -> "Usuario no encontrado"
                else -> "Error del servidor"
            }
            Result.failure(Exception(mensaje))
        } catch (e: Exception) {
            Result.failure(e)
        }
    }
}