package com.example.marketsystem.repository

import com.example.marketsystem.api.ApiService
import com.example.marketsystem.models.LoginRequest
import com.example.marketsystem.models.LoginResponse
import com.example.marketsystem.models.RegistroRequest
import com.example.marketsystem.models.RegistroResponse
import retrofit2.HttpException

class AuthRepository(private val apiService: ApiService) {

    /**
     * Gestiona el inicio de sesión contra el backend .NET
     */
    suspend fun login(correo: String, contrasena: String): Result<LoginResponse> {
        return try {
            val response = apiService.login(LoginRequest(correo, contrasena))
            Result.success(response)
        } catch (e: HttpException) {
            val mensaje = when (e.code()) {
                401 -> "Contraseña incorrecta"
                404 -> "El correo no está registrado"
                else -> "Error del servidor: ${e.code()}"
            }
            Result.failure(Exception(mensaje))
        } catch (e: Exception) {
            Result.failure(Exception("Error de conexión: Verifica que el backend esté corriendo"))
        }
    }

    /**
     * Gestiona el registro de nuevos clientes
     */
    suspend fun registro(request: RegistroRequest): Result<RegistroResponse> {
        return try {
            val response = apiService.registro(request)
            Result.success(response)
        } catch (e: HttpException) {
            val mensaje = when (e.code()) {
                409 -> "Este correo ya está registrado como Cliente o Vendedor" // Regla de negocio
                400 -> "Datos de registro inválidos"
                else -> "Error al registrar: ${e.code()}"
            }
            Result.failure(Exception(mensaje))
        } catch (e: Exception) {
            Result.failure(Exception("No se pudo conectar con el servidor para el registro"))
        }
    }
}