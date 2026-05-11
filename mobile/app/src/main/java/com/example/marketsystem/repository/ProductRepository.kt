package com.example.marketsystem.repository

import com.example.marketsystem.api.RetrofitClient
import com.example.marketsystem.models.ProductoResponse

class ProductRepository {
    // Cambiamos .instance por .apiService
    private val apiService = RetrofitClient.apiService

    suspend fun getProductos(): List<ProductoResponse> {
        return apiService.getProductos()
    }
}