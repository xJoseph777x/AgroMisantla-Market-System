package com.example.marketsystem.api

import com.example.marketsystem.models.*
import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.POST

interface ApiService {

    // --- AUTENTICACIÓN Y REGISTRO ---

    /**
     * Endpoint para iniciar sesión
     * URL completa: http://10.0.2.2:5284/api/Auth/login
     */
    @POST("Auth/login")
    suspend fun login(@Body request: LoginRequest): LoginResponse

    /**
     * Endpoint para registrar nuevos clientes
     * URL completa: http://10.0.2.2:5284/api/Auth/registro
     */
    @POST("Auth/registro")
    suspend fun registro(@Body request: RegistroRequest): RegistroResponse


    // --- PRODUCTOS ---

    /**
     * Obtiene el catálogo de productos agrícolas
     * URL completa: http://10.0.2.2:5284/api/productos
     */
    @GET("api/Producto")
    suspend fun getProductos(): List<ProductoResponse>
}