package com.example.marketsystem.repository

import com.example.marketsystem.api.ApiService
import com.example.marketsystem.models.Producto
import retrofit2.HttpException

class ProductRepository(private val apiService: ApiService) {

    /**
     * Obtiene la lista de productos desde el backend en .NET
     * @return Result con la lista de productos o el error capturado
     */
    suspend fun getProductos(): Result<List<Producto>> {
        return try {
            val response = apiService.getProductos()
            Result.success(response)
        } catch (e: HttpException) {
            // Manejo de errores específicos del servidor (ej. 404, 500)
            val mensaje = when(e.code()) {
                404 -> "Catálogo de productos no encontrado"
                500 -> "Error interno del servidor agrícola"
                else -> "Error al obtener productos: ${e.message()}"
            }
            Result.failure(Exception(mensaje))
        } catch (e: Exception) {
            // Errores de red (sin internet, timeout)
            Result.failure(Exception("No se pudo conectar con el servidor. Verifica tu conexión."))
        }
    }
}