package com.example.marketsystem.api
import com.example.marketsystem.models.* // Importará los modelos que haremos en el paso 2
import retrofit2.http.*

interface ApiService {
    @GET("productos")
    suspend fun getProductos(): List<Producto>

    @POST("auth/login")
    suspend fun login(@Body request: LoginRequest): LoginResponse
}