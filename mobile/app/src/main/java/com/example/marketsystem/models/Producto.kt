package com.example.marketsystem.models
import com.google.gson.annotations.SerializedName

data class Producto(
    @SerializedName("idProducto") val id: Int,
    val nombre: String,
    val precio: Double,
    val existencias: Int,
    val activo: String
)